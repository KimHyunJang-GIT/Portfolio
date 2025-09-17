// 게임에서 사용하는 데이터 정의 영역

using UnityEngine;

/// <summary>
/// Scene 데이터 정의
/// </summary>
namespace GameLogic.Datas
{
    public struct PlaceablesTable
    {
        public int index;                   // 테이블 인덱스
        public Vector2Int size;             // 크기   
        public string idleImage;            // 기본 이미지
        public string buildImage;           // 건설 이미지
        public int expire;                  // 건설 완료 시간
    }

    public struct WorkTable
    {
        public int index;                   // 테이블 인덱스
        public int expire;                  // 워크 완료 시간
        public string name;                 // 생산 이름
        public string workingImage;         // 일하는중 이미지
        public string completeImage;        // 완료 이미지
    }

    public struct ItemTable
    {
        public int index;                   // 테이블 인덱스
        public int sell;                    // 판매 가격
        public string name;                 // 아이템 이름
        public string iconImage;            // 아이콘 이미지
    }
}
