using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Hourmorrow.Porch
{
    public sealed partial class PorchCheck
    {
        // Opt-in only. Render the same small probe through the actual foreground shader on and off
        // protected areas, then sample its center from this player's framebuffer.
        IEnumerator CheckSight()
        {
            var cam = room.view.roomCamera;
            var foreground = room.view.autumn.Foreground;
            var marks = new List<Vector2>();
            var block = new MaterialPropertyBlock();
            foreground.GetPropertyBlock(block);
            var tile = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tile.SetPixels(new[] { Color.magenta, Color.magenta, Color.magenta, Color.magenta });
            tile.Apply();
            var sprite = Sprite.Create(tile, new Rect(0, 0, 2, 2), Vector2.one * .5f, 10);
            void Probe(Vector2 point)
            {
                var square = new GameObject("Sight sample").AddComponent<SpriteRenderer>();
                square.sprite = sprite;
                square.transform.position = point;
                square.sharedMaterial = foreground.sharedMaterial;
                square.sortingOrder = foreground.sortingOrder;
                square.SetPropertyBlock(block);
                marks.Add(point);
            }
            Vector2 Top(Bounds b) => new Vector2(b.min.x + .21f, b.max.y);
            Probe(room.Motor.Feet + Vector2.up);
            Probe(room.view.actor.Foot);
            Probe(new Vector2(room.left.bounds.max.x - .08f, room.left.bounds.max.y));
            if (room.Motor.Climbing)
            {
                Probe(Top(room.route.terrace.bounds));
                Probe(new Vector2(room.route.wall.bounds.min.x + .4f, room.route.terrace.bounds.max.y + 1.15f));
            }
            else
            {
                Probe(Top(room.dish.bounds));
                Probe(Top(room.right.bounds));
            }
            Probe(new Vector2(-3, 4.8f)); // open air must retain the positive control
            yield return new WaitForEndOfFrame();

            try
            {
                Require(foreground.sharedMaterial == room.view.scenery.foreground && foreground.sortingOrder > 26,
                    "test foreground");
                var pixels = new Texture2D(1, 1, TextureFormat.RGB24, false);
                int clear = 0;
                for (int i = 0; i < marks.Count; ++i)
                {
                    var p = cam.WorldToScreenPoint(marks[i]);
                    Require(cam.pixelRect.Contains(p), $"offscreen probe {i}");
                    pixels.ReadPixels(new Rect(Mathf.Floor(p.x), Mathf.Floor(p.y), 1, 1), 0, 0, false);
                    var color = pixels.GetPixel(0, 0);
                    bool visible = color.r > .83f && color.g < .16f && color.b > .83f;
                    Require(visible == (i == marks.Count - 1), $"probe {i} {color} at {p}");
                    if (!visible) ++clear;
                }
                Debug.Log($"[T05] foreground=GPU protected={clear} visibleControl=True climb={room.Motor.Climbing} night={room.view.scenery.Night}");
                End(true, "T05 clear sight");
            }
            catch (System.Exception e) { End(false, e.Message); }
        }
    }
}
