using UnityEngine;

public class FingerDebugProbe : MonoBehaviour
{
    private Animator anim;
    private Transform rightIndex;
    private Transform leftIndex;
    private Quaternion lastRightRot;
    private Quaternion lastLeftRot;
    private float timer;
    
    void Start()
    {
        anim = GetComponent<Animator>();
        rightIndex = anim.GetBoneTransform(HumanBodyBones.RightIndexProximal);
        leftIndex = anim.GetBoneTransform(HumanBodyBones.LeftIndexProximal);

        if (rightIndex != null) lastRightRot = rightIndex.localRotation;
        if (leftIndex != null) lastLeftRot = leftIndex.localRotation;
    }

    
    void Update()
    {
        timer += Time.deltaTime;
        if (timer < 0.2f) return;
        timer = 0f;
        float rDelta = rightIndex ? Quaternion.Angle(lastRightRot, rightIndex.localRotation) : -1f;
        float lDelta = leftIndex ? Quaternion.Angle(lastLeftRot, leftIndex.localRotation) : -1f;

        if (rightIndex) lastRightRot = rightIndex.localRotation;
        if (leftIndex) lastLeftRot = leftIndex.localRotation;

        string l0Info = GetLayerDebug(0);
        string l1Info = anim.layerCount > 1 ? GetLayerDebug(1) : "Yoxdur";
    }

    private string GetLayerDebug(int layer)
    {
        var clips = anim.GetCurrentAnimatorClipInfo(layer);
        string clipNames = clips.Length > 0 ? $"{clips[0].clip.name} ({clips[0].weight:F2})" : "Boþ";
        if (clips.Length > 1) clipNames += $"++ {clips[1].clip.name} ({clips[1].weight:F2})";
        return $"{clipNames} | Weight:{anim.GetLayerWeight(layer):F2} | Keçid:{anim.IsInTransition(layer)}";
    }
}

