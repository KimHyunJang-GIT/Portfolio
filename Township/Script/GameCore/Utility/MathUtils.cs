using UnityEngine;

namespace GameCore.Utils
{
    public class Math
    {
        public const float HalfPI2Deg = 90f;

        /// <summary>
        /// 실수 제곱근 리턴
        /// </summary>
        /// <param name="f"></param>
        /// <returns></returns>
        public static float SqrMag(float f)
        {
            return (f * f);
        }
        /// <summary>
        /// 점 p3가 점 p1, 점 p2 평면 사이에 위치 하는지를 검사한다
        /// </summary>
        /// <param name="p1"></param>
        /// <param name="p2"></param>
        /// <param name="p3"></param>
        /// <returns></returns>
        public static bool BetweenPlaneSide(Vector3 p1, Vector3 p2, Vector3 p3)
        {
            Plane plane1 = new Plane((p2 - p1).normalized, p1);
            Plane plane2 = new Plane((p1 - p2).normalized, p2);
            return (plane1.GetSide(p3) && plane2.GetSide(p3)) ? true : false;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        public static float RandomFloat(float min, float max)
        {
            if (min > max)
            {
                float temp = max; max = min; min = temp;
            }
            float randNum = Random.Range(min, max);
            randNum = Mathf.Clamp(randNum, min, max);
            return randNum;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <param name="sign"></param>
        /// <returns></returns>
        public static int RandomInt(int min, int max, bool sign = false)
        {
            if (min > max)
            {
                int temp = max; max = min; min = temp;
            }
            int randNum = Random.Range(min, max + 1);
            randNum = Mathf.Clamp(randNum, min, max);

            // 음,양수 부호를 랜덤으로 넘겨준다. 
            if (sign)
            {
                randNum *= RandomSign();
            }

            return randNum;
        }
        /// <summary>
        /// random float between 0 and 1.
        /// </summary>
        /// <returns></returns>
        public static float RandomFloat01()
        {
            return RandomFloat(0f, 1f);
        }
        /// <summary>
        /// random bool. Equal chance of True or False.
        /// </summary>
        /// <returns></returns>
        public static bool RandomBool()
        {
            return RandomInt(0, 1) == 0;
        }
        /// <summary>
        /// 정수의 음,양수 부호를 랜덤으로 넘겨준다. 
        /// </summary>
        /// <returns></returns>
        public static int RandomSign()
        {
            return (RandomInt(0, 2) == 0) ? -1 : 1;
        }

        /// <summary>
        /// 제로베이스 반올림하여 정수형으로 넘겨준다.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int RoundFromZeroToInt(float value)
        {
            return (int)System.Math.Round((double)value, System.MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// 백분률로 계산된 값의 소수점을 반올림 한 후 넘겨준다.
        /// </summary>
        /// <param name="percent"></param>
        /// <param name="rate"></param>
        /// <returns></returns>
        public static float Rate2Percent(float percent, float rate)
        {
            return (rate == 0.0f) ? 0.0f : Mathf.Round(percent * (0.01f * rate));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="direction"></param>
        /// <returns></returns>
		public static float HorizontalAngle(Vector3 direction)
        {
            return Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dir"></param>
        /// <returns></returns>
        public static float DirToTheta(Vector3 dir)
        {
            return Mathf.Atan2(-dir.x, -dir.z);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="radian"></param>
        /// <returns></returns>
        public static float RadianIn2PI(float radian)
        {
            float PI_2 = (Mathf.PI * 2.0f);

            int n2PIMulti = (int)(radian / PI_2);
            float radianTheta = radian - n2PIMulti * PI_2;

            if (radianTheta < 0.0f)
            {
                return radianTheta + PI_2;
            }

            return radianTheta;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dir"></param>
        /// <param name="angle"></param>
        /// <returns></returns>
        public static bool SightAngle(Vector3 dir, float angle)
        {
            if (dir.magnitude <= 0.1f)
            {
                return true;
            }

            dir.z = 0.0f;
            float targetTheta = Math.DirToTheta(dir);

            float halfPI = Mathf.PI * 0.5f;
            float radianTheta = Math.RadianIn2PI(targetTheta - angle + halfPI * 0.5f);
            if (halfPI >= radianTheta)
            {
                return true;
            }

            return false;
        }
        /// <summary>
        /// The angle between dirA and dirB around axis
        /// </summary>
        /// <param name="dirA"></param>
        /// <param name="dirB"></param>
        /// <param name="axis"></param>
        /// <returns></returns>
        public static float AngleAroundAxis(Vector3 dirA, Vector3 dirB, Vector3 axis)
        {
            // Project A and B onto the plane orthogonal target axis
            dirA = dirA - Vector3.Project(dirA, axis);
            dirB = dirB - Vector3.Project(dirB, axis);

            // Find (positive) angle between A and B
            float angle = Vector3.Angle(dirA, dirB);

            // Return angle multiplied with 1 or -1
            return angle * (Vector3.Dot(axis, Vector3.Cross(dirA, dirB)) < 0 ? -1 : 1);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="plane"></param>
        /// <param name="ray"></param>
        /// <returns></returns>
        public static Vector3 PlaneRayIntersection(Plane plane, Ray ray)
        {
            float dist = 0.0f;
            plane.Raycast(ray, out dist);
            return ray.GetPoint(dist);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="worldPoint"></param>
        /// <returns></returns>
		public static Vector3 WorldPointToScreenSpace(Vector3 worldPoint)
        {
            // Set up a ray corresponding to the screen position
            if (Camera.main == null)
            {
                DLogger.Warning("ScreenPointToWorldPoint main camera is null !");
                return Vector3.zero;
            }

            // Find out where the ray intersects with the plane
            return Camera.main.WorldToScreenPoint(worldPoint);
        }
        /// <summary>
        /// 카메라 뷰포트 내에 위치하는지를 판단한다
        /// </summary>
        /// <param name="worldPoint"></param>
        /// <returns></returns>
        public static bool WorldPointInViewport(Vector3 worldPoint)
        {
            Vector3 viewPoint = Camera.main.WorldToViewportPoint(worldPoint);
            if (viewPoint.x < 0f || viewPoint.x > 1f ||
                viewPoint.y < 0f || viewPoint.y > 1f)
                return false;

            return true;
        }

        /// <summary>
        /// 뷰포트 값 투영(카메라가 뒤에 있을때 잘못된 값을 투영)
        /// </summary>
        /// <param name="camera"></param>
        /// <param name="worldPos"></param>
        /// <returns></returns>
        public static Vector3 WorldToViewportPointProjected(Camera camera, Vector3 worldPos)
        {
            if (camera != null && camera.transform != null)
            {
                Transform cameraTransform = camera.transform;
                Vector3 vectorFromCam = worldPos - cameraTransform.position;
                float camNormDot = Vector3.Dot(cameraTransform.forward, vectorFromCam);
                if (camNormDot <= 0)
                {
                    // we are behind the camera forward facing plane, project the position in front of the plane
                    Vector3 proj = (cameraTransform.forward * camNormDot * 1.01f);
                    worldPos = cameraTransform.position + (vectorFromCam - proj);
                }

                return camera.WorldToViewportPoint(worldPos);
            }

            return Vector3.zero;
        }

        /// <summary>
        /// 뷰포트 값 투영(카메라가 뒤에 있을때 잘못된 값을 투영)
        /// </summary>
        /// <param name="camera"></param>
        /// <param name="worldPos"></param>
        /// <returns></returns>
        public static Vector3 WorldToScreenPointProjected(Camera camera, Vector3 worldPos)
        {
            if (camera != null && camera.transform != null)
            {
                Transform cameraTransform = camera.transform;
                Vector3 vectorFromCam = worldPos - cameraTransform.position;
                float camNormDot = Vector3.Dot(cameraTransform.forward, vectorFromCam);
                if (camNormDot <= 0)
                {
                    // we are behind the camera forward facing plane, project the position in front of the plane
                    Vector3 proj = (cameraTransform.forward * camNormDot * 1.01f);
                    worldPos = cameraTransform.position + (vectorFromCam - proj);
                }

                return camera.WorldToScreenPoint(worldPos);
            }

            return Vector3.zero;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="screenPoint"></param>
        /// <param name="plane"></param>
        /// <param name="camera"></param>
        /// <returns></returns>
		public static Vector3 ScreenPointToWorldPointOnPlane(Vector3 screenPoint, Plane plane, Camera camera)
        {
            // Set up a ray corresponding to the screen position
            Ray ray = camera.ScreenPointToRay(screenPoint);

            // Find out where the ray intersects with the plane
            return PlaneRayIntersection(plane, ray);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="look"></param>
        /// <param name="eye"></param>
        /// <returns></returns>
		public static Quaternion LookRotation(Vector3 look, Vector3 eye)
        {
            return Quaternion.LookRotation((look - eye).normalized, Vector3.up);
        }
        /// <summary>
        /// Easing equation for a circular (sqrt(1-t^2)) ease-in 
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static float EaseInCirc(float start, float end, float value)
        {
            end -= start;
            return -end * (Mathf.Sqrt(1 - value * value) - 1) + start;
        }

        public static float EaseInOutCubic(float start, float end, float value)
        {
            value /= .5f;
            end -= start;
            if (value < 1) return end * 0.5f * value * value * value + start;
            value -= 2;
            return end * 0.5f * (value * value * value + 2) + start;
        }
    }
}

