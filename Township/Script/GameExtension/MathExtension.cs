using UnityEngine;

/// <summary>
/// 게임 수식 확장 클래스
/// </summary>

namespace GameLogic.Extension
{
    public static class MathExtensions
    {
        /// <summary>
        /// 실수 제곱근 리턴
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public static float ToSqrMag(this float from)
        {
            return (from * from);
        }
        /// <summary>
        /// 실수형(0~1) -> 정수형(0~100) 백분률로 환산
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public static int ToPercentage(this float from)
        {
            return Mathf.FloorToInt(from * 100f);
        }
        /// <summary>
        /// 실수형(0~1) -> 정수형(0~1000) 천분률로 환산
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public static int ToPerThousand(this float from)
        {
            return Mathf.FloorToInt(from * 1000f);
        }
        /// <summary>
        /// 실수형(0~1) -> 정수형(0~100) 백분률로 환산
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public static float ToFloatPercentage(this float from)
        {
            return from * 100f;
        }
        /// <summary>
        /// 정수형(0~100) -> 실수형(0~1) 백분률로 환산
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public static float ToPercentage01(this int from)
        {
            return (from * 0.01f);
        }
        /// <summary>
        /// 실수형(0~100) -> 실수형(0~1) 백분률로 환산
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public static float ToPercentage01(this float from)
        {
            return (from * 0.01f);
        }
        /// <summary>
        /// 만분률 정수를 부동소수로 환산한다. 
        /// </summary>
        /// <param name="percent"></param>
        /// <param name="rate"></param>
        /// <returns></returns>
        public static float ToPerTenThousand01(this int from)
        {
            return (from * 0.0001f);
        }
        /// <summary>
        /// 벡터의 길이를 설정한다.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        public static Vector3 AddLength(this Vector3 from, float size)
        {
            float magnitude = Vector3.Magnitude(from) + size;
            Vector3 vectorNormalized = Vector3.Normalize(from);
            return Vector3.Scale(vectorNormalized, new Vector3(magnitude, magnitude, magnitude));
        }
        /// <summary>
        /// 점에서 무한의 선으로 투영되는 점을 반환한다.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="linePoint"></param>
        /// <param name="lineVec"></param>
        /// <returns></returns>
        public static Vector3 ProjectOnLine(this Vector3 from, Vector3 linePoint, Vector3 lineVec)
        {
            Vector3 linePointToPoint = from - linePoint;
            return linePoint + lineVec * Vector3.Dot(linePointToPoint, lineVec);
        }
        /// <summary>
        /// 두 벡터간 사이각(360기준)을 얻는다.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        public static float ToAngle(this Vector3 from, Vector3 to)
        {
            return Mathf.Acos(Mathf.Clamp(Vector3.Dot(from, to), -1f, 1f)) * Mathf.Rad2Deg;
        }
        /// <summary>
        /// Y축이 0인 X,Z축 벡터를 넘긴다
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public static Vector3 ToXZ(this Vector3 from)
        {
            return new Vector3(from.x, 0f, from.z);
        }
        /// <summary>
        /// Z축이 0인 X,Y축 벡터를 넘긴다
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public static Vector3 ToXY(this Vector3 from)
        {
            return new Vector3(from.x, from.y, 0f);
        }
        /// <summary>
        /// Y축이 0인 X,Z축 벡터를 넘긴다
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public static Vector2 ToXZVec2(this Vector3 from)
        {
            return new Vector2(from.x, from.z);
        }
        /// <summary>
        /// Y축이 0인 X,Z축 노말 벡터를 넘긴다
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public static Vector3 NormalizedXZ(this Vector3 from)
        {
            return (new Vector3(from.x, 0f, from.z)).normalized;
        }
        /// <summary>
        /// 회전 벡터로 변환 (스케일 비적용)
        /// </summary>
        /// <param name="rotation"></param>
        /// <param name="from"></param>
        /// <returns></returns>
        public static Vector3 ToRotationVector(this Quaternion rotation, Vector3 from)
        {
            return (rotation * from);
        }
        /// <summary>
        /// 월드 벡터로 변환 (스케일 비적용)
        /// </summary>
        /// <param name="transform"></param>
        /// <param name="from"></param>
        /// <returns></returns>
        public static Vector3 ToTransformVector(this Transform transform, Vector3 from)
        {
            return (transform.rotation * from + transform.position);
        }
        /// <summary>
        /// 백분률 랜덤 확률에 따른 a(성공) b(실패) 결과값을 구분
        /// </summary>
        /// <param name="from"></param>
        /// <param name="succ"></param>
        /// <param name="faile"></param>
        /// <returns></returns>
        public static float ToRandomCase(this int from, float succ, float faile)
        {
            if (from == 0) return faile;
            return (Random.Range(1, 101) > from) ? faile : succ;
        }
        /// <summary>
        /// 천분률 랜덤 확률에 따른 a(성공) b(실패) 결과값을 구분
        /// </summary>
        /// <param name="from"></param>
        /// <param name="succ"></param>
        /// <param name="faile"></param>
        /// <returns></returns>
        public static float ToRandomCase2(this int from, float succ, float faile)
        {
            if (from == 0) return faile;
            return (Random.Range(1, 1001) > from) ? faile : succ;
        }
        /// <summary>
        /// 백분률 랜덤 확률에 따른 성공(true) 실패(false) 결과값을 구분
        /// </summary>
        /// <param name="from"></param>
        /// <param name="succ"></param>
        /// <param name="faile"></param>
        /// <returns></returns>
        public static bool ToRandomCase(this int from, bool succ, bool faile)
        {
            if (from == 0) return faile;
            return (Random.Range(1, 101) > from) ? faile : succ;
        }
        /// <summary>
        /// 천분률 랜덤 확률에 따른 성공(true) 실패(false) 결과값을 구분
        /// </summary>
        /// <param name="from"></param>
        /// <param name="succ"></param>
        /// <param name="faile"></param>
        /// <returns></returns>
        public static bool ToRandomCase2(this int from, bool succ, bool faile)
        {
            if (from == 0) return faile;
            return (Random.Range(1, 1001) > from) ? faile : succ;
        }
        /// <summary>
        /// 백분률 랜덤 확률에 따른 결과값을 true / fals로 구분
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public static bool ToRandomProb(this float from)
        {
            return ToRandomProb(from.ToPercentage());
        }
        /// <summary>
        /// 천분률 랜덤 확률에 따른 결과값을 true / fals로 구분
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public static bool ToRandomProb2(this float from)
        {
            return ToRandomProb2(from.ToPerThousand());
        }
        /// <summary>
        /// 백분률 랜덤 확률에 따른 결과값을 true / fals로 구분
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public static bool ToRandomProb(this int from)
        {
            if (from == 0f) return false;
            return (Random.Range(1, 101) > from) ? false : true;
        }
        /// <summary>
        /// 천분률 랜덤 확률에 따른 결과값을 true / fals로 구분
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public static bool ToRandomProb2(this int from)
        {
            if (from == 0f) return false;
            return (Random.Range(1, 1001) > from) ? false : true;
        }
        /// <summary>
        /// 양수형 실수 랜덤 확률값을 대입하여 곱셉의 결과값을 정수로 산출
        /// </summary>
        /// <param name="from"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        public static int ToRandomMul(this int from, float min, float max)
        {
            if (from == 0) return 0;
            return Mathf.FloorToInt((float)from * Random.Range(min, max));
        }
        /// <summary>
        /// X,Z 좌표 기준으로한 랜덤 벡터를 넘긴다
        /// </summary>
        /// <param name="from"></param>
        /// <param name="range"></param>
        /// <returns></returns>
        public static Vector3 ToRandom(this Vector3 from, float range)
        {
            return new Vector3(
                Random.Range(from.x - range, from.x + range), from.y,
                Random.Range(from.z - range, from.z + range));
        }

        /// <summary>
        /// (Vector3) 두 벡터간의 거리차를 구한다.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        public static float Distance(this Vector3 from, Vector3 to)
        {
            return Vector3.Distance(from, to);
        }

        /// <summary>
        /// (Vector2) 두 벡터간의 거리차를 구한다.
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <returns></returns>
        public static float Distance(this Vector2 from, Vector2 to)
        {
            return Vector2.Distance(from, to);
        }

        /// <summary>
        /// 주어진 오브젝트 Transform의 좌표를 기준으로한 위치를 변환한다.
        /// </summary>
        /// <param name="transform"></param>
        /// <param name="position"></param>
        /// <returns></returns>
        public static Vector3 MultiplyPosition(this Transform transform, Vector3 position)
        {
            if (transform == null)
            {
                return position;
            }

            return transform.worldToLocalMatrix.MultiplyPoint3x4(position);
        }
    }
}