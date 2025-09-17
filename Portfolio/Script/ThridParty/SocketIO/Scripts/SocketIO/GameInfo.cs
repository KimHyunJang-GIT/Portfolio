using UnityEngine;
using System;
using System.Collections;

/*
 * Defines the TicTacToe Game Info data structure.
 */

public static class GlobalVariables
{
    public static string LobbyIP { get; set; }
    public static uint UserUsn { get; set; }
    public static int UserExp { get; set; }
    public static string UserName { get; set; }
    public static int GameServerID { get; set; }
    public static int GameRoomID { get; set; }
    public static string GameServerIP { get; set; }
    public static ushort GameServerPort { get; set; }
    public static uint GameRoomKey { get; set; }
    public static string GameTeam = "N"; // 소속팀('A' or 'B')
    public static int pingAccCount { get; set; }
    public static int UserChannel { get; set; }
    public static int UserPosX { get; set; }
    public static int UserPosY { get; set; }
};
