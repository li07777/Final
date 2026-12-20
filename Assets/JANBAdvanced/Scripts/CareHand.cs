using UnityEngine;

namespace Starlight
{
    public sealed partial class Journey
    {
        Transform palm, thumb, carriedMilk;
        readonly Transform[] fingers = new Transform[4], joints = new Transform[4];
        float pickupAt = -10, feedAt = -10, handPhase;

        void SetupCareHand()
        {
            palm = view.transform.Find("Care hand");
            if (!palm) return;
            thumb = palm.Find("Thumb");
            carriedMilk = palm.Find("Carried milk");
            for (int i = 0; i < fingers.Length; i++)
            {
                fingers[i] = palm.Find("Finger " + i);
                joints[i] = fingers[i].Find("Joint");
            }
        }

        void LateUpdate()
        {
            if(!initialized)return;
            DrawSparks();
            UpdateEncounter();
            UpdateHud();
            if (!palm) return;
            bool show = !tutorial && !timeUp && !intro && !failed && (!transition || Time.time - feedAt < 1.25f);
            if (palm.gameObject.activeSelf != show) palm.gameObject.SetActive(show);
            if (!show || paused) return;

            bool holding = Has("bottle");
            float pickup = Mathf.Clamp01((Time.time - pickupAt) / .62f);
            float reach = Mathf.Sin(Mathf.PI * pickup);
            float grip = holding ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.27f, .72f, pickup)) : 0;
            float feed = feedAt < 0 ? 0 : Mathf.SmoothStep(0, 1, Mathf.Clamp01((Time.time - feedAt) / .58f));
            float lower = feedAt < 0 ? 0 : Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.94f, 1.25f, Time.time - feedAt));
            carriedMilk.gameObject.SetActive(holding && pickup > .31f);

            float motion = Mathf.Clamp01(player.velocity.magnitude / 4);
            handPhase += Time.deltaTime * Mathf.Lerp(2, 11, motion);
            Vector3 rest = Vector3.Lerp(new Vector3(.155f,-.193f,.32f),new Vector3(.145f,-.115f,.32f),grip);
            rest += new Vector3(.006f * motion * Mathf.Cos(handPhase),(.003f+.005f*motion)*Mathf.Sin(handPhase),0);
            Vector3 pos = Vector3.Lerp(rest,new Vector3(.037f,-.052f,.395f),reach);
            // Follow the visible baby's direction, keeping the bottle below the face.
            if (feed > 0)
            {
                Vector3 local = view.transform.InverseTransformPoint(BabyPosition(points["baby"]));
                Vector3 aim = local * (.37f / Mathf.Max(.2f, local.z));
                pos = Vector3.Lerp(pos, aim + new Vector3(.085f,-.079f,-.03f), feed);
            }
            palm.localPosition = pos - Vector3.up * (.25f * lower);
            palm.localRotation = Quaternion.Euler(12+18*feed, -10, Mathf.Lerp(-19,9,grip)+43*feed);
            thumb.localRotation = Quaternion.Euler(0,0,Mathf.Lerp(-37,0,grip));
            for (int i = 0; i < fingers.Length; i++)
            {
                fingers[i].localRotation = Quaternion.Euler((i-1.5f)*7*(1-grip), Mathf.Lerp(32,0,grip),0);
                joints[i].localRotation = Quaternion.Euler(0,Mathf.Lerp(47,0,grip),0);
            }
        }
    }
}
