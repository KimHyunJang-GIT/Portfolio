#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

using Portfolio.Utils;
using Portfolio.Datas;
using Portfolio.Define;
using Portfolio.Extension;

public partial class Weapon
{
    Transform getFireTriggerOffset(int fireTriggerIndex)
    {
        return GetFireTrigger(fireTriggerIndex);
    }


    void OnDrawGizmos()
    {
        Color gizmoColor = Gizmos.color;
        Color hadleColor = Handles.color;

        onDrawGizmos();

        Gizmos.color = gizmoColor;
        Handles.color = hadleColor;
    }


    protected virtual void onDrawGizmos()
    {
        if (this is SkillWeapon)
            return;
    }


    void drawRect(Vector3 center, Vector3 offset, Quaternion rot, float angle = 0f)
    {
        Quaternion tempRot = Quaternion.Euler(0f, angle, 0f);
        Vector3 p0 = center + rot * tempRot * (offset + new Vector3(-0.2f, 0f, 0));
        Vector3 p1 = center + rot * tempRot * (offset + new Vector3(-0.2f, 0f, FiringDist));
        Vector3 p2 = center + rot * tempRot * (offset + new Vector3(0.2f, 0f, FiringDist));
        Vector3 p3 = center + rot * tempRot * (offset + new Vector3(0.2f, 0f, 0f));
        Vector3[] points = new Vector3[]
        { p0, p1
        , p1, p2
        , p2, p3
        , p3, p0
        };
        Handles.DrawLines(points);
    }
}

#endif
