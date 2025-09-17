using Portfolio.Utils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ANIM_EVENT
{
    NONE,

    SKILL_CAST = 1,
    SKILL_STOP = 2,


    ATTACK = 1000,
    ATTACK_END,

    JUMP_UP = 2000,
    JUMP_DOWN,
    JUMP_LAND,

    TUMBLING_CAST = 3000,
    TUMBLING_STOP,
}

/// <summary>
/// Animation Key Event Fuction
/// </summary>
public class AnimEventController : ActorController
{
    public override void Init(GameActor actor)
    {
        base.Init(actor);
    }

    public void OnAnimEvent(ANIM_EVENT eventID)
    {
    }

    public void OnKeyEvent_SkillFunc(ANIM_EVENT eventID)
    {
    }

    public void OnKeyEvent_PlaySound(int index)
    {
    }

    public void OnKeyEvent_FootStep(int index)
    {
        DLogger.Log($"AnimEventController.OnKeyEvent_FootStep() : [{index}]");
    }

    public void OnKeyEvent_PlayEffect(int index)
    {
        DLogger.Log($"AnimEventController.OnKeyEvent_PlayEffect() : [{index}]");
    }

    public void OnKeyEvent_CameraShake(int index)
    {
        DLogger.Log($"AnimEventController.OnKeyEvent_CameraShake() : [{index}]");
    }

    public void OnKeyEvent_PostEffect(string index)
    {
        DLogger.Log($"AnimEventController.OnKeyEvent_PostEffect() : [{index}]");
    }

    void OnKeyEvent_ColorBlend(string param)
    {
        DLogger.Log($"AnimEventController.OnKeyEvent_ColorBlend() : [{param}]");
    }
}



