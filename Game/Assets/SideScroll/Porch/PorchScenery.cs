using UnityEngine;

namespace Hourmorrow.Porch
{
    // Main settings and optional studies all share the original collision and camera rig.
    public sealed class PorchScenery : MonoBehaviour
    {
        public Sprite sunwood, moonworks, cloister, flowers, gear, lantern, ironwork;
        public SpriteRenderer leftBank, rightBank, terrace, leftFlowers, terraceFlowers;
        public SpriteRenderer bell, trim, dial;
        public Material rim, moonStone, foreground;
        public Sprite[] studies;
        public Material studySurface;
        public bool Night { get; private set; }
        public int Study { get; private set; } = -1;
        public bool Preview => Study >= 0;
        public string Title { get; private set; }
        public float TitleUntil { get; private set; }

        static readonly int Edge = Shader.PropertyToID("_StudyEdge");
        static readonly string[] Titles =
        {
            "钴蓝残像", "折叠回廊", "红色刻度", "月隙水坝", "星港夜航",
            "鲸落星潮", "黑日观测站", "日蚀总台", "云端车站"
        };
        int lastStudy = -1;
        bool wasTower;
        Material bankDay;
        MaterialPropertyBlock deck;

        static readonly int GripRange = Shader.PropertyToID("_GripRange");
        SpriteRenderer wheel, wheelR, lamp, glow, halo;
        SpriteRenderer[] ink;
        Sprite bridge, oak, daisies;
        Vector3 leftScale, rightScale, terraceScale, flowerScale, daisyScale;
        Material original, wallDay;
        PorchRoom room;

        public void Setup(PorchRoom source)
        {
            room = source;
            bridge = leftBank.sprite;
            oak = rightBank.sprite;
            daisies = leftFlowers.sprite;
            leftScale = leftBank.transform.localScale;
            rightScale = rightBank.transform.localScale;
            terraceScale = terrace.transform.localScale;
            flowerScale = leftFlowers.transform.localScale;
            daisyScale = terraceFlowers.transform.localScale;
            ink = source.view.actor.Ink;
            original = source.view.actor.hood.sharedMaterial;
            wallDay = room.route.pier.sharedMaterial;
            bankDay = leftBank.sharedMaterial;
            deck = new MaterialPropertyBlock();
            wheel = Image(gear, -31);
            wheelR = Image(gear, -28);
            lamp = Image(lantern, -24);
            glow = Image(source.view.beaconLight.sprite, -23);
            halo = Image(source.view.beaconLight.sprite, -4);
            wheel.color = new Color(.35f, .52f, .79f, .48f);
            wheelR.color = new Color(.49f, .62f, .87f, .76f);
            var face = new MaterialPropertyBlock();
            var x = source.route.Layout.Wall.min.x;
            face.SetVector(GripRange, new Vector4(x, x + 1.5f, 1, 0));
            source.route.pier.SetPropertyBlock(face);
            source.view.autumn.SetForeground(foreground);
            Select(System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "--tower") >= 0);
        }

        SpriteRenderer Image(Sprite sprite, int order)
        {
            var image = new GameObject(sprite.name).AddComponent<SpriteRenderer>();
            image.transform.SetParent(transform, false);
            image.sprite = sprite;
            image.sortingOrder = order;
            return image;
        }

        public void MainSetting() => Select(Preview ? wasTower : !Night);

        public void NextStudy(bool previous)
        {
            int count = studies.Length;
            if (count == 0) return;
            if (!Preview) wasTower = Night;
            if (lastStudy == -1 && previous) lastStudy = 0;
            lastStudy = (lastStudy + (previous ? -1 : 1) + count) % count;
            Select(lastStudy < 7, lastStudy);
        }

        void Surface(SpriteRenderer image)
        {
            image.sharedMaterial = Preview ? studySurface : bankDay;
            if (!Preview)
            {
                image.SetPropertyBlock(null);
                return;
            }
            var p = image.transform.position;
            deck.SetVector(Edge, new Vector4(p.x, p.y, image.flipX ? 1 : -1, Study));
            image.SetPropertyBlock(deck);
        }

        void Select(bool night, int study = -1)
        {
            Night = night;
            Study = study;
            Title = Preview ? Titles[Study] : night ? "钟塔" : "银杏林";
            TitleUntil = room.Elapsed + 2.1f;
            room.view.valley.sprite = Preview ? studies[Study] : night ? moonworks : sunwood;
            bool masonry = night || Preview;
            leftBank.sprite = terrace.sprite = masonry ? cloister : bridge;
            rightBank.sprite = masonry ? cloister : oak;
            rightBank.flipX = masonry;
            leftBank.transform.localScale = masonry ? new Vector3(.975f, .94f, 1) : leftScale;
            rightBank.transform.localScale = masonry ? new Vector3(.91f, 1.06f, 1) : rightScale;
            terrace.transform.localScale = masonry ? new Vector3(1.16f, 1.3f, 1) : terraceScale;
            leftFlowers.sprite = terraceFlowers.sprite = night ? flowers : daisies;
            leftFlowers.transform.localScale = night ? new Vector3(.267f, .267f, 1) : flowerScale;
            terraceFlowers.transform.localScale = night ? new Vector3(.192f, .192f, 1) : daisyScale;
            Surface(leftBank);
            Surface(rightBank);
            Surface(terrace);
            leftFlowers.enabled = !Preview || study == 5;
            wheel.enabled = wheelR.enabled = lamp.enabled = glow.enabled = night && !Preview;
            halo.enabled = night;
            foreach (var part in ink) part.sharedMaterial = night ? rim : original;
            trim.sharedMaterial = bell.sharedMaterial = night ? moonStone : wallDay;
            dial.color = night ? new Color(.57f, .64f, .88f) : Color.white;
            room.view.autumn.Decorate(night ? ironwork : null, Preview);
        }

        public void Draw(Camera cam, float t)
        {
            var m = room.Motor;
            var pier = room.route.pier;
            var finish = Night && m.Grippy ? moonStone : wallDay;
            if (pier.sharedMaterial != finish) pier.sharedMaterial = finish;
            room.view.autumn.ClearEdges(room);
            if (!Night) return;
            halo.transform.position = new Vector3(m.Feet.x, m.Feet.y + .86f);
            halo.transform.localScale = Vector3.one * (Preview ? 1.74f : 1.5f);
            // A soft ink wash reduces competition from high-contrast print behind the hood and ring.
            halo.color = Preview ? new Color(.021f, .025f, .052f, .82f) : new Color(.61f, .81f, 1, .264f);
            if (Preview) return;
            var eye = cam.transform.position;
            float top = eye.y + cam.orthographicSize;
            float half = cam.orthographicSize * cam.aspect;
            float scroll = eye.x * .76f;
            float lift = (eye.y - 2) * .72f;
            // In front of the painted nave but behind every walkable surface.
            wheel.transform.SetPositionAndRotation(new Vector3(scroll - half - .24f, lift + .58f),
                Quaternion.Euler(0, 0, 10 + t * 3.8f));
            wheel.transform.localScale = Vector3.one * 1.09f;
            wheelR.transform.SetPositionAndRotation(new Vector3(scroll + half - .33f, lift + 2.14f),
                Quaternion.Euler(0, 0, 8 - t * 4.7f));
            wheelR.transform.localScale = Vector3.one * 1.48f;
            float sway = 2.3f * Mathf.Sin(t * 1.31f);
            lamp.transform.SetPositionAndRotation(new Vector3(scroll + (m.Climbing ? 2.67f : 3.49f), top + .23f),
                Quaternion.Euler(0, 0, sway));
            lamp.transform.localScale = Vector3.one * .516f;
            glow.transform.position = lamp.transform.TransformPoint(0, -4.20f, 0);
            glow.transform.localScale = Vector3.one * 1.11f;
            glow.color = new Color(1, .682f, .325f, .35f + .034f * Mathf.Sin(5.1f * t));
        }
    }
}
