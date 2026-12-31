using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Hourmorrow.Porch
{
    public sealed partial class PorchCheck
    {
        void CheckStudies()
        {
            var set = room.view.scenery;
            var m = room.Motor;
            var state = new KeyboardState();
            if (frame > 1)
                Require(Keyboard.current == otherKeyboard && room.Keys == pad && pad.enabled, "isolated input");
            if (At(8)) state.Set(Key.F1, true);
            if (At(12)) Still("forest");
            for (int i = 0; i < set.studies.Length; ++i)
            {
                int startAt = 16 + i * 20;
                if (At(startAt)) state.Set(Key.F6, true);
                if (!At(startAt + 12)) continue;
                Require(set.Study == i && room.view.valley.sprite == set.studies[i] &&
                    m.StandingOn == Support.Left && room.Attempts == 1, "study " + i);
                Require(set.leftBank.sharedMaterial == set.studySurface && set.studySurface.shader.isSupported,
                    "study surface");
                Still(set.studies[i].name);
            }

            if (At(201)) state.Set(Key.P, true);
            if (At(206))
            {
                Require(room.Paused, "hold");
                caught = room.Steps;
                heldFoot = room.view.actor.Foot;
                heldDish = room.dish.transform.position;
                state.Set(Key.LeftShift, true);
                state.Set(Key.F6, true);
            }
            if (At(212))
            {
                Require(set.Study == set.studies.Length - 2, "previous");
                state.Set(Key.F5, true);
            }
            if (At(218))
            {
                Require(!set.Preview && set.Night == Arg("--tower") && caught == room.Steps &&
                    heldFoot == room.view.actor.Foot && heldDish == room.dish.transform.position, "exit study");
                state.Set(Key.P, true);
            }
            if (At(224)) state.Set(Key.F5, true);
            if (At(231)) Still("other");
            if (At(248)) state.Set(Key.Tab, true);
            if (During(270,343) || During(390,453)) state.Set(Key.D, true);
            if (During(453,523)) state.Set(Key.A, true);
            if (During(270,288) || During(310,314) || During(370,390) ||
                During(411,415) || During(453,457) || During(475,479)) state.Set(Key.Space, true);
            if (At(277) || At(282) || At(314) || At(357) || At(446) || At(480)) state.Set(Key.F6, true);
            if (At(318))
            {
                Require(m.DoubleCount == 1 && set.Study == 1, "midair switch");
                Still("studio-jump");
            }
            if (At(359)) Require(m.StandingOn == Support.Terrace, "switched landing");
            if (At(449))
            {
                Require(m.Sliding && set.Study == 3, "switch on grip");
                Still("studio-grip");
            }
            if (At(528))
            {
                Require(m.Arrived && m.WallCount == 1 && m.DoubleCount == 3 &&
                    room.Attempts == 1 && m.StandingOn == Support.Summit, "study ascent");
                CheckScene();
                Still("studio-bell");
            }
            if (At(532)) state.Set(Key.R, true);
            if (At(538))
            {
                Require(room.Attempts == 2 && m.StandingOn == Support.Left && set.Study == 4, "study retry");
                Debug.Log($"[T05] settings={set.studies.Length} reverse=True held=True switchesDuringClimb=6 summit=True retry=True isolatedKeyboard=True");
                End(true, "T05 alternate settings, live switches, ascent and retry");
                return;
            }
            InputSystem.QueueStateEvent(pad, state);
        }
    }
}
