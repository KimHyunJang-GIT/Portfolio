using System;
using Unity.VisualScripting;

/// <summary>
/// 시간 확장 클래스
/// </summary>

namespace GameLogic.Extension
{
    public static class TimeExtension
    {
        public static long GetElapsedSecondsSinceEpoch(this DateTime time)
        {
            DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc); // Unix 에포크
            return (long)(time - epoch).TotalSeconds; // 경과된 초 계산
        }
    }
}
