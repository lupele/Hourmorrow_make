using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Hourmorrow.Porch
{
    // Play the production controller through a private Input System keyboard.
    public sealed partial class PorchCheck
    {
        bool footfalls, turned, swept, landed, echoSeen;
        int lockedStep, lockedSamples, ridingSamples, poses, hoods, hems;
        Support lockedSurface;
        float anchorX, maxSlip, planeError;
        long caught;
        Vector3 heldFoot, heldDish;
        Vector2 size, center;

        void CheckFootfalls()
        {
            var m = room.Motor;
            var k = room.view.actor;
            var g = k.Gait;
            var art = k.transform;
            if (frame == 1)
            {
                size = room.hero.size;
                center = room.hero.offset;
                Require(room.hero.GetComponentsInChildren<Collider2D>(true).Length == 1 &&
                    !art.GetComponentInChildren<Rigidbody2D>(true), "visual physics");
                Require(art.GetComponentsInChildren<SpriteRenderer>(true).Length == 10, "unexpected body art");
            }
            Require(size == room.hero.size && center == room.hero.offset &&
                ((Vector2)room.hero.bounds.size - size).sqrMagnitude < 1e-8f &&
                ((Vector2)room.hero.bounds.center - m.Feet - center).sqrMagnitude < 1e-8f, "body changed");
            Require(((Vector2)art.position - m.Feet).sqrMagnitude < 1e-8f, "body art lags motor");
            if (!m.Climbing)
                Require(((Vector2)platform.position - room.dish.attachedRigidbody.position).sqrMagnitude < 1e-8f, "pan lags collider");
            Require(g.Grounded == (m.StandingOn != Support.Air), "stance");
            Require(k.Facing == (m.Sliding ? -1 : m.Facing), "turn delay");
            Require(k.lining.enabled && k.lining.sprite == k.art.hems[(int)k.Hem], "missing robe");
            hoods |= 1 << (int)k.Head;
            poses |= 1 << (int)k.Cloth;
            hems |= 1 << (int)k.Hem;
            if (g.Grounded)
            {
                var b = room.Surface(m.StandingOn);
                var foot = k.Foot;
                Require(foot.x >= b.min.x && foot.x <= b.max.x, "support beyond edge");
                planeError = Mathf.Max(planeError, Mathf.Abs(foot.y - b.max.y));
                var footArt = k.shoes[g.Plant];
                Require(footArt.enabled && footArt.transform.localRotation == Quaternion.identity &&
                    (Vector2)footArt.transform.localPosition == g.Sole(g.Plant), "drawn foot");
                float hem = k.lining.transform.position.y - foot.y;
                Require(hem >= .065f && hem < .25f, "short hem");
                if (g.Running && !k.Landing) Require(hem < .207f, "exposed stride");
                Require((room.view.shadow.transform.position - foot - Vector3.up * .006f).sqrMagnitude < 1e-8f, "contact shadow");
                float x = foot.x - b.center.x;
                if (lockedStep == g.Serial && lockedSurface == m.StandingOn)
                {
                    float drift = Mathf.Abs(x - anchorX);
                    maxSlip = Mathf.Max(maxSlip, drift);
                    ++lockedSamples;
                    if (m.StandingOn == Support.Dish) ++ridingSamples;
                }
                else
                {
                    anchorX = x;
                    lockedStep = g.Serial;
                }
                Require(maxSlip < .0001f && planeError < .0001f, $"contact drift {maxSlip:F6} gap {planeError:F6} x={foot.x:F4} motor={m.Feet.x:F4} anchor={anchorX:F4} local={g.Sole(g.Plant).x:F4}");
            }
            lockedSurface = m.StandingOn;
            turned |= k.Pivoting && k.Facing == -1;
            swept |= k.Hem == HemFrame.Sweep && g.Running;
            landed |= k.Hem == HemFrame.Flare && k.Landing;
            if (At(12)) Snap("watch");
            if (At(29)) Snap("stride");
            if (At(38)) Snap("turn");
            if (At(46)) Snap("return");
            if (At(80)) Snap("gather");
            if (At(106)) Snap("flight");
            if (At(134)) Snap("glide");
            if (At(164))
            {
                Require(room.Paused && m.StandingOn == Support.Dish && k.Landing, "catch pan");
                caught = room.Steps;
                heldFoot = k.Foot;
                heldDish = room.dish.transform.position;
                Snap("contact");
            }
            if (At(176))
                Require(caught == room.Steps && heldFoot == k.Foot && heldDish == room.dish.transform.position, "pause drift");
            if (At(192))
            {
                Require(room.Paused && room.Steps == caught + 4 && k.Landing && heldDish != room.dish.transform.position, "pose step");
                Snap("settle");
            }
            if (At(252))
            {
                Require(!room.Paused && m.StandingOn == Support.Dish && ridingSamples > 20, "resume");
                Snap("riding");
            }
            if (At(338))
            {
                var echo = room.view.transform.Find("Borrowed light");
                Require(echo && echo.gameObject.activeInHierarchy && echo.position.y < m.EchoOrigin.y &&
                    !echo.GetComponentInChildren<Collider2D>(true) && !echo.GetComponentInChildren<Rigidbody2D>(true) &&
                    !g.Grounded && m.VerticalSpeed > 0 && !k.ring.gameObject.activeSelf, "decorative echo");
                echoSeen = true;
                Snap("borrow");
            }
            if (At(378)) Require(m.StandingOn == Support.Terrace && !room.view.transform.Find("Borrowed light").gameObject.activeSelf, "after echo");
            if (At(467))
            {
                Require(m.Sliding && k.Facing < 0, "grip pose");
                Snap("grip");
            }
            if (At(547))
            {
                Debug.Log($"[T05] samples={lockedSamples} dishSamples={ridingSamples} drift={maxSlip:F7} verticalGap={planeError:F7} body={size:F3} offset={center:F3}");
                Debug.Log($"[T05] hoods=0x{hoods:X} cloaks=0x{poses:X} hems=0x{hems:X} turn={turned} running={swept} landing={landed} echo={echoSeen} pauseTick={caught}");
                Require(m.Arrived && m.StandingOn == Support.Summit && lockedSamples > 35 &&
                    turned && swept && landed && echoSeen && hems == 15, "footfall coverage");
                End(true, "T05 short cloak, contact, inspection and echo");
                return;
            }

            var state = new KeyboardState();
            if (During(20,36) || During(82,149) || During(225,231) || During(290,363) || During(410,473))
                state.Set(Key.D, true);
            if (During(36,52) || During(234,240) || During(473,543)) state.Set(Key.A, true);
            if (During(68,98) || During(290,308) || During(330,334) || During(390,410) ||
                During(431,435) || During(473,477) || During(495,499)) state.Set(Key.Space, true);
            if (At(58)) state.Set(Key.R, true);
            if (At(74)) state.Set(Key.L, true);
            if (At(178) || At(184)) state.Set(Key.Period, true);
            if (At(205)) state.Set(Key.P, true);
            if (At(268)) state.Set(Key.Tab, true);
            InputSystem.QueueStateEvent(pad, state);
        }
    }
}
