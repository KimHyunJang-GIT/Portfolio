using System.Collections.Generic;

using UnityEngine;

using Portfolio.Utils;

using Portfolio.Define;
using Portfolio.Extension;

/// <summary>
/// 캐릭터 스탯 클래스
/// </summary>
public struct CharacterStatData
{
	public bool IsLeader;					// 리더
	public bool IsLock;                     // 잠금

	private const int SkillKindsCount = 3;  // 액티브, 패시브 스킬에 가질수 있는 갯수

	public byte Code;						// 코드
	public byte VariCode;					// 베리코드
	public int Grade;						// 등급
	public int AwakeGrade;					// 각성등급
	public int CharacterTableID;			// 테이블 아이디
	public int CharacterLevel;				// 레벨
	public int EnchantLevel;				// 강화 레벨
	public int TranscendCount;				// 초월 횟수  

    public ulong CharacterID;				// 서버 아이디
	public long Exp;						// 현재 경험치
}