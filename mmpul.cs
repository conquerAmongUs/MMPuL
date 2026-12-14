using BepInEx;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;
using UnityEngine.AddressableAssets;
using AmongUs.Data;
using AmongUs.GameOptions;
using AmongUs.InnerNet.GameDataMessages;
using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using Hazel;
using InnerNet;
using Il2CppInterop.Runtime.Injection;


namespace MMPuL
{
    [BepInPlugin("MMPuL", "MMPuL", "1.11.1")]
    public class MultiModePlugin : BasePlugin
    {
		/*
		
		МОД БЫЛ НАПИСАН С ИСПОЛЬЗОВАНИЕМ AI
		ПОЭТОМУ ТУТ МОЖЕТ БЫТЬ ОЧЕНЬ МНОГО НЕАКТУАЛЬНЫХ КОММЕНТАРИЕВ
		ТАК КАК МНЕ ЛЕНЬ ИХ УДАЛЯТЬ
		
		*/
		public enum GM {
			Classic,
			Zombie,
			HotPotato,
			FreezeTag,
			Traffic,
			FFA,
			CNR,
			RoomRush,
			Hitman,
		}
        public static byte GameModeTab = 1;
		public static int SettingTab = 1;
		public static string mmpulver = "1.11.1"; public static byte mmpulverHue = 100; public static byte mmpulverHueLast = 100; public const byte mmpulverX = 1; public const byte mmpulverY = 11; public const byte mmpulverZ = 1; 
		
        public static bool ShowMenu = true;
		public static float alpha = 0.5f;
		public static bool mobilebuttonHide = false;
		public static float mobilebuttonOffset;
		public static float mobilebuttonHeight;
		public static float mobilebuttonSizeMulti;
		public static float nextSendTime = 0f;
		public static IGameOptions SavedLobbyOptionsBackup = null;
		public static bool NeedToResetLobby = false;
		public static float ResetTimer = 0f;
		public static bool endfromgame = false;
		public static int ChanceofDeath = 0;
		public static bool NoImpLadderDChance = false;
		public static bool AllowColorCommand = false;
		public static bool AllowColorFortegreen = false;
		public static string ChatWinText = "";
		public static bool disabledChatWinText = false;
		public static string ImpsStr = "";
		public static string CrewStr = "";
		public static Dictionary<byte, int> KillCounts = new Dictionary<byte, int>();
		public static List<KeyValuePair<byte, string>> ClassicImpLines = new List<KeyValuePair<byte, string>>();
		public static string KillsSuffix(byte id) {KillCounts.TryGetValue(id, out int k); return $"—килы:{k}";}
		public static bool flipSkeld;
		public static bool unlockmmpulverHue = false;
		public static bool mobilebuttonRGB = false;
		public static bool menuRgb = false;
		public static bool menuRemoveBox = false;
		
		public static Dictionary<byte, uint> playerVersions = new();
		public static uint PackVersion(byte hue, byte major, byte minor, byte patch) {return (uint)(hue | (major << 8) | (minor << 16) | (patch << 24));}
		public static (byte hue, byte major, byte minor, byte patch) UnpackVersion(uint value) {return ((byte)value,(byte)(value >> 8),(byte)(value >> 16),(byte)(value >> 24));}
		
		private static byte[] savedTasks = null;
		private static bool SameTasks = false;
		
		public static bool hideDebug = false;
		
		public static string modifiedLobbyText = $"⚠⚠⚠ Лобби модифицированно модом MMPuL {mmpulver} by @hostmods (тг)";
		public static string RulesTextClassic = "";
		public static string RulesTextClassicHnS = "";
		public static string RulesTextClassicSSParty = "";
		public static string RulesTextClassicChaos = "";
		public static string RulesTextMiniGameClone = "";
		public static string RulesTextMiniGameSchool = "";
		public static string RulesTextZombie = "";
		public static string RulesTextHotPotato = "";
		public static string RulesTextFreezeTag = "";
		public static string RulesTextTraffic = "";
		public static string RulesTextFFA = "";
		public static string RulesTextCNR = "";
		public static string RulesTextRoomRush = "";
		public static string RulesTextHitman = "";
		// classic
		public static int impcount = 1;
		public static bool MoreImpsMode = false;
		
		public static bool IsChaosActive = false;
		public static bool ChaosMode = false;
		public static float ChaosInterval = 5f; // Интервал в секундах
		
		public static bool IsSSPartyActive = false;
		public static bool IsSSPartySwapActive = false;
		public static bool SSPartyMode = false;
		public static bool SSPartyEveryMode = false;
		public static bool SSPartySwapMode = false;
		public static PlayerControl TargetPlayer = null;
		public static int selectedPlayer = 0;
		// minigames
		private static float _miniGamesTimer = 0f;
		private static bool _miniGamesApplied = false;
		
		private static Dictionary<byte, int> MiniGameCloneFails = new Dictionary<byte, int>();
		private static int MiniGameCloneMaxFails = 2;
		private static bool MiniGameCloneActive = false;
		private static bool MiniGameClone = false;
		
		private static Dictionary<byte, int> MiniGameSchoolFails = new Dictionary<byte, int>();
		private static int MiniGameSchoolMaxFails = 2;
		private static bool MiniGameSchoolActive = false;
		private static bool MiniGameSchool = false;
		// zombie
        public static float InfectionDistance = 1.5f;
		public static float ZombieMatchDuration = 60f; // Выбранная длительность матча в меню (по умолчанию 60с)
		private static float _zombieMatchTimer = 0f;    // Секундомер текущего матча
		public static sbyte _savedImpostorId = -1;
		public static float ZombieSpeedSetting = 1.0f; // Дефолтная скорость зомби
		public static float ZombieVisionSetting = 0.25f; // Дефолтная скорость зомби
		public static bool ZombieSpawnImmediately = false;

        private static bool _zombieGameActive = false;
        private static float _zombieTimer = 0f;
        private static bool _patientZeroSpawned = false;
		// hot potato
		// hot potato настройки
		public static float PotatoTransferDistance = 1.5f;   // Дистанция передачи (синхронизирована с InfectionDistance)
		public static float PotatoDetonationTime = 15f;     // Через сколько взрывается картошка (10-30s)
		public static float PotatoTransferCooldown = 1.0f;  // Кулдаун передачи (0.75-1.5s)
		public static float PotatoMatchDuration = 60f;      // Длительность матча (60-300s)
		
		// hot potato системные таймеры
		public static bool NeedToSnapHost = false;
		public static float HostSnapTimer = 0f;
		public static Vector2 HostTargetSnapPosition = Vector2.zero;
		private static float _potatoGlobalTimer = 0f;       // Общий таймер матча
		private static float _potatoSpawnTimer = 0f;        // Таймер до выдачи первой картошки (10с)
		private static float _potatoDetonationTimer = 0f;   // Внутренний таймер тика картошки у игрока
		private static float _potatoCooldownTimer = 0f;     // Таймер кулдауна после передачи
		private static byte _playerWithPotatoId = 255;      // ID игрока, у которого сейчас картошка (255 - ни у кого)
		private static bool _potatoGameActive = false;
		private static bool _firstPotatoSpawned = false;
		private static bool _potatoBlackWarningTriggered = false; // <-- НОВОЕ: флаг для защиты от спама пакетами смены цвета
		// freeze tag
		// --- FREEZE TAG НАСТРОЙКИ ---
		public static float FreezeDistance = 1.5f;          // Дистанция заморозки/разморозки
		public static float FreezeDeathTime = 15f;          // Время до смерти во льду (5-30s)
		public static float TaggerFreezeCooldown = 1.5f;    // Кулдаун заморозки для салки (0.5-3s)
		public static float CrewUnfreezeCooldown = 1.5f;    // Кулдаун разморозки для мирных (0.5-3s)
		public static float FreezeMatchDuration = 90f;      // Время раунда (60-300s)
		public static int TaggerCount = 1;                  // Количество салок (1-3)
		public static float TaggerSpeedMod = 1.25f;         // Множитель скорости салки (1.0-2.0x)

		// --- FREEZE TAG СИСТЕМНЫЕ ТАЙМЕРЫ И СОСТОЯНИЯ ---
		private static bool _freezeTagGameActive = false;
		private static float _freezeTagGlobalTimer = 0f;
		private static bool _freezeTagStarted = false;
		public static Dictionary<byte, float> FrozenTimers = new Dictionary<byte, float>();   // ID игрока -> сколько он уже во льду
		public static Dictionary<byte, float> PlayerCooldowns = new Dictionary<byte, float>(); // ID игрока -> его личный кулдаун действий
		public static List<byte> TaggerIds = new List<byte>();                                // Список ID выбранных салок
		
		// --- НАСТРОЙКИ СВЕТОФОРА ---
		public static float TrafficGreenDuration = 5f;      // Время зеленого света (3-15s)
		public static float TrafficYellowDuration = 0.5f;    // Время желтого света (0.25-1s)
		public static float TrafficRedDuration = 5f;        // Время красного света (3-15s)
		public static float TrafficRedDelay = 2f;         // Задержка перед наказанием (0.2-1s)
		public static float TrafficMatchDuration = 60f;   

		// --- СИСТЕМНЫЕ ПЕРЕМЕННЫЕ СВЕТОФОРА ---
		public enum TrafficState { Green, Yellow, Red }
		public static TrafficState CurrentTrafficState = TrafficState.Green;
		private static bool _trafficGameActive = false;
		private static float _trafficStateTimer = 0f;
		private static float _trafficGlobalTimer = 0f;
		private static float _trafficRedGraceTimer = 0f;
		public static bool IsRedLightActive = false;
		private static bool _trafficGraceActive = false;
		private static bool _trafficOnlyOne = false;

		// Позиции игроков в момент включения КРАСНОГО света
		public static Dictionary<byte, Vector2> TrafficRedPositions = new Dictionary<byte, Vector2>();
		// Список ID игроков, которые выполнили все задания и получили иммунитет
		public static List<byte> TrafficCompletedPlayers = new List<byte>();
		
		// FFA
		public static bool IsFFAActive = false;
		public static bool IsTeamFFAActive = false;
		public static int WinningTeamId = -1;
		
		public static bool teamFFA = false;
		public static byte selectedTeamsFFA = 2;
		public static Dictionary<byte, int> playerTeams = new Dictionary<byte, int>();
		
		// --- НАСТРОЙКИ COPS & ROBBERS ---
		public static float CopsCatchDistance = 1.0f;
		public static int CopsCount = 1;
		public static float CopsMatchDuration = 180f;
		public static float CopsCatchCooldownDuration = 0.5f;

		// --- СИСТЕМНЫЕ ПЕРЕМЕННЫЕ ---
		private static bool _copsGameActive = false;
		private static bool _copsTeleported = false;
		private static bool _copsReady = false;
		private static float _copsGlobalTimer = 0f;
		private static Dictionary<byte, bool> IsInJail = new Dictionary<byte, bool>(); // ID -> в тюрьме ли
		// Словарь для отслеживания времени последней поимки: <PlayerId, Time>
		private static Dictionary<int, float> _copCatchCooldowns = new Dictionary<int, float>();
		
		// zabeg
		public static bool RoomRushActive = false;
		public static float RoomRushTimer = 20f;
		
		// хитман
		public static Dictionary<byte, byte> hitmanTargets = new Dictionary<byte, byte>();
		public static bool hitmanGameActive = false;
		public static int hitmanMatchId = 0;

		// Убирает игрока из цепочки целей: охотник на него получает его цель.
		public static void HitmanRemovePlayer(byte removed)
		{
			byte hunter = 255;
			foreach (var kv in hitmanTargets)
			{
				if (kv.Value == removed && kv.Key != removed) { hunter = kv.Key; break; }
			}
			bool hasNext = hitmanTargets.TryGetValue(removed, out byte next);
			hitmanTargets.Remove(removed);
			if (hunter == 255) return;
			if (!hasNext || next == hunter)
			{
				hitmanTargets.Remove(hunter); // остался один — охотиться не на кого
				return;
			}
			hitmanTargets[hunter] = next;
			var newRed = GameData.Instance.GetPlayerById(next);
			var Hunter = GameData.Instance.GetPlayerById(hunter);
			if (newRed != null && newRed.Object != null && Hunter != null)
			{
				BatchedMessage batch = new BatchedMessage(Hunter.ClientId);
				batch.QueueSetColor(newRed.Object, 0);
				batch.FinishBatch();
			}
		}
		public static float hitmanMatchDuration = 120f;
		
        // Ключ - PlayerId, Значение - ID цвета
        public static Dictionary<byte, int> TrackedColors = new Dictionary<byte, int>();
		
		public static ConfigEntry<string> knopkaDlyaOtkritiyaMenuMMPuL;
		public static ConfigEntry<string> knopkaDlyaOtpravkiPravil;
		public static ConfigEntry<string> knopkaDlyaOtpravkiNastroek;

        public override void Load()
        {
			MMPuLConfig.Load();
			LoadGameSettings();
            var harmony = new Harmony("MMPuL");
            harmony.PatchAll();
            AddComponent<MMPuLGUI>();
			
			ClassInjector.RegisterTypeInIl2Cpp<Coroutines>();
			var obj = new GameObject("Coroutines");
			UnityEngine.Object.DontDestroyOnLoad(obj);
			obj.hideFlags = HideFlags.HideAndDontSave;
			obj.AddComponent<Coroutines>();
			
			knopkaDlyaOtkritiyaMenuMMPuL = Config.Bind("MMPuL",
                                "MenuKey",
                                "F3",
                                "Кнопка для открытися меню MMPuL. Список всех доступных кнопок: https://docs.unity3d.com/Packages/com.unity.tiny@0.16/api/Unity.Tiny.Input.KeyCode.html");
			knopkaDlyaOtpravkiPravil = Config.Bind("MMPuL",
                                "RulesKey",
                                "F1",
                                "Кнопка для отправки правил выбранного режима в чат. Список всех доступных кнопок: https://docs.unity3d.com/Packages/com.unity.tiny@0.16/api/Unity.Tiny.Input.KeyCode.html");
			knopkaDlyaOtpravkiNastroek = Config.Bind("MMPuL",
                                "SettingsKey",
                                "F2",
                                "Кнопка для отправки настроек выбранного режима в чат. Список всех доступных кнопок: https://docs.unity3d.com/Packages/com.unity.tiny@0.16/api/Unity.Tiny.Input.KeyCode.html");

        }
			
		private static void LoadGameSettings()
		{
			hideDebug = MMPuLConfig.GetBool("hideDebug", false);
			alpha = MMPuLConfig.GetFloat("alpha", 0.5f);
			menuRgb = MMPuLConfig.GetBool("menuRgb", false);
			menuRemoveBox = MMPuLConfig.GetBool("menuRemoveBox", false);
			ChanceofDeath = MMPuLConfig.GetInt("ChanceofDeath", 0);
			mmpulverHue = (byte)MMPuLConfig.GetInt("mmpulverHue", 100); mmpulverHueLast = mmpulverHue;
			disabledChatWinText = MMPuLConfig.GetBool("disabledChatWinText", false);
			AllowColorCommand = MMPuLConfig.GetBool("AllowColorCommand", false);
			AllowColorFortegreen = MMPuLConfig.GetBool("AllowColorFortegreen", false);
			unlockmmpulverHue = MMPuLConfig.GetBool("unlockmmpulverHue", false); if (mmpulverHue % 10 != 0 && mmpulverHue != 255) unlockmmpulverHue = true;
			if (Application.isMobilePlatform)
			{
				mobilebuttonHide = MMPuLConfig.GetBool("mobilebuttonHide", false);
				mobilebuttonRGB = MMPuLConfig.GetBool("mobilebuttonRGB", false);
				mobilebuttonSizeMulti = MMPuLConfig.GetFloat("mobilebuttonSizeMulti", 1f);
				mobilebuttonOffset = MMPuLConfig.GetFloat("mobilebuttonOffset", 15f);
				mobilebuttonHeight = MMPuLConfig.GetFloat("mobilebuttonHeight", 150f);
			}
			// Стандартный режим
			MoreImpsMode = MMPuLConfig.GetBool("MoreImpsMode", false);
			impcount = MMPuLConfig.GetInt("impcount", 3);

			ChaosMode = MMPuLConfig.GetBool("ChaosMode", false);
			ChaosInterval = MMPuLConfig.GetFloat("ChaosInterval", 5f);

			SSPartyMode = MMPuLConfig.GetBool("SSPartyMode", false);
			SSPartyEveryMode = MMPuLConfig.GetBool("SSPartyEveryMode", false);
			SSPartySwapMode = MMPuLConfig.GetBool("SSPartySwapMode", false);

			// Мини-игры
			SameTasks = MMPuLConfig.GetBool("SameTasks", false);
			MiniGameClone = MMPuLConfig.GetBool("MiniGameClone", false);
			MiniGameCloneMaxFails = MMPuLConfig.GetInt("MiniGameCloneMaxFails", 3);
			MiniGameSchool = MMPuLConfig.GetBool("MiniGameSchool", false);
			MiniGameSchoolMaxFails = MMPuLConfig.GetInt("MiniGameSchoolMaxFails", 3);

			// Зомби режим
			ZombieSpawnImmediately = MMPuLConfig.GetBool("ZombieSpawnImmediately", false);
			InfectionDistance = MMPuLConfig.GetFloat("InfectionDistance", 1f);
			ZombieMatchDuration = MMPuLConfig.GetFloat("ZombieMatchDuration", 60f);
			ZombieSpeedSetting = MMPuLConfig.GetFloat("ZombieSpeedSetting", 1f);
			ZombieVisionSetting = MMPuLConfig.GetFloat("ZombieVisionSetting", 1f);

			// Горячая картошка
			PotatoTransferDistance = MMPuLConfig.GetFloat("PotatoTransferDistance", 1f);
			PotatoDetonationTime = MMPuLConfig.GetFloat("PotatoDetonationTime", 15f);
			PotatoTransferCooldown = MMPuLConfig.GetFloat("PotatoTransferCooldown", 1f);
			PotatoMatchDuration = MMPuLConfig.GetFloat("PotatoMatchDuration", 120f);

			// Заморозки
			FreezeDistance = MMPuLConfig.GetFloat("FreezeDistance", 1f);
			FreezeDeathTime = MMPuLConfig.GetFloat("FreezeDeathTime", 10f);
			TaggerFreezeCooldown = MMPuLConfig.GetFloat("TaggerFreezeCooldown", 1f);
			CrewUnfreezeCooldown = MMPuLConfig.GetFloat("CrewUnfreezeCooldown", 1f);
			FreezeMatchDuration = MMPuLConfig.GetFloat("FreezeMatchDuration", 120f);
			TaggerCount = MMPuLConfig.GetInt("TaggerCount", 1);
			TaggerSpeedMod = MMPuLConfig.GetFloat("TaggerSpeedMod", 1f);

			// Светофор
			_trafficOnlyOne = MMPuLConfig.GetBool("_trafficOnlyOne", false);
			TrafficGreenDuration = MMPuLConfig.GetFloat("TrafficGreenDuration", 10f);
			TrafficYellowDuration = MMPuLConfig.GetFloat("TrafficYellowDuration", 1f);
			TrafficRedDuration = MMPuLConfig.GetFloat("TrafficRedDuration", 10f);
			TrafficMatchDuration = MMPuLConfig.GetFloat("TrafficMatchDuration", 120f);

			// ffa
			teamFFA = MMPuLConfig.GetBool("teamFFA", false);
			selectedTeamsFFA = (byte)MMPuLConfig.GetInt("selectedTeamsFFA", 2);

			// Копы и преступники
			CopsCatchDistance = MMPuLConfig.GetFloat("CopsCatchDistance", 1f);
			CopsCatchCooldownDuration = MMPuLConfig.GetFloat("CopsCatchCooldownDuration", 1f);
			CopsCount = MMPuLConfig.GetInt("CopsCount", 1);
			CopsMatchDuration = MMPuLConfig.GetFloat("CopsMatchDuration", 120f);

			// Забег на скорость
			RoomRushTimer = Mathf.Clamp(MMPuLConfig.GetFloat("RoomRushTimer", 20f), 10f, 45f);
			
			hitmanMatchDuration = MMPuLConfig.GetFloat("hitmanMatchDuration", 120f);
			
			RulesTextClassic = MMPuLConfig.GetString("RulesTextClassic", "Правила режима Классический:\n\nЧлены Экипажа должны вычислить и выкинуть с корабля всех Предателей путём голосования либо выполнить все задания. Предатели должны убить или выкинуть весь экипаж путём голосования. Предатели так же могут устроить саботаж и если Члены Экипажа не успеют вовремя починить то предталеи так же победят.");
			RulesTextClassicHnS = MMPuLConfig.GetString("RulesTextClassicHnS", "Правила режима Прятки:\n\nМирные прячутца а предатели ищют.");
			RulesTextClassicChaos = MMPuLConfig.GetString("RulesTextClassicChaos", "Правила под-режима Хаос:\n\nГлавные задачи Мирных и предателей такие же как и в классике, но каждые несколько секунд случайному живому игроку будет выдаваться случайная скорость/зрение/кд убийства.");
			RulesTextClassicSSParty = MMPuLConfig.GetString("RulesTextClassicSSParty", "Правила под-режима Морф Вечеринка:\n\nГлавные задачи Мирных и предателей такие же как и в классике, но у всех игроков одинаковый облик, а если включен 'Свап' то все игроки меняются друг с другом обликами.");
			RulesTextMiniGameClone = MMPuLConfig.GetString("RulesTextMiniGameClone", "Правила мини-игры Клон:\n\nЧлены Экипажа должны выполнить все свои задания и оставаться в живых. Предатели должны убить весь экипаж, предатель должен морфнуться в того игрока которого хочет убить, если предатель морфнулся в Игрока №1 а убил Игрока №2 то это будет считаться нарушением правил.");
			RulesTextMiniGameSchool = MMPuLConfig.GetString("RulesTextMiniGameSchool", "Правила мини-игра Школа:\n\nЧлены Экипажа должны выполнить все свои задания и оставаться в живых. Предатели должны убить весь экипаж, предатель должен убивать только в коридорах.");
			RulesTextZombie = MMPuLConfig.GetString("RulesTextZombie", "Правила режима Зомби:\n\nЦель Мирных (Голубых) выжить определенное количество секунд, цель Зобми (Зелёных) заразить всех Мирных. В начале игры Нулевой пациент (Предатель) заражается сразу/спустя 20 секунд, после этого он может заражать других игроков проходя рядом с ними. Заражённые игроки также могут заражать остальных.");
			RulesTextHotPotato = MMPuLConfig.GetString("RulesTextHotPotato", "Правила режима Горячая Картошка:\n\nЦель Мирных (Голубых) выжить последним. В начале игры случайному игроку выдаётся картошка (Оранжевый). Игроки могут передавать картошку пройдя рядом, за 3 секунды до взрыва картошка становится чёрной, когда игрок взрывается и отправляется в призраки случайному человеку выдаётся картошка до тех пор пока не останется один игрок.");
			RulesTextFreezeTag = MMPuLConfig.GetString("RulesTextFreezeTag", "Правила режима Заморозки:\n\nЦель Мирных (Лаймовых/Голубых) выжить определенное количество секунд, цель Таггеров (Красных) заморозить всех Мирных. Мирные могут размараживать замороженных игроков, чтобы разморозить или заморозить игрока нужно просто пройти рядом с ним, замороженные игроки не могут двигаться а так же если быть замороженным слишком долго то вы умрёте.");
			RulesTextTraffic = MMPuLConfig.GetString("RulesTextTraffic", "Правила режима Светофор:\n\nЦель выполнить/выполнить-первым все задания. Когда ваш цвет лаймовый или жёлтый вы можете двигаться. Когда ваш цвет красный вам запрещено двигаться иначе вы умрёте. После выполнения всех заданий вы станете голубым.");
			RulesTextFFA = MMPuLConfig.GetString("RulesTextFFA", "Правила режима Все Против Всех:\n\nНикаких правил тупо мочим друг друга, все игроки являются предателями, последний(яя) выживший(ая) игрок/команда побеждает.");
			RulesTextCNR = MMPuLConfig.GetString("RulesTextCNR", "Правила режима Копы И Преступники:\n\nЦель Мирных (Черных/Желтых) выжить определенное количество секунд, цель Копов (Синих) поймать всех преступников. Чтобы поймать/освободить преступника нужно просто пройти рядом. Когда вас поймают вы тпхнитесь на случайный люк, станете желтым и не сможете двигаться до тех пор пока вас не освободят.");
			RulesTextRoomRush = MMPuLConfig.GetString("RulesTextRoomRush", "Правила режима Забег На Скорость:\n\nЦель добраться до нужной комнаты как можно быстрее, если вы прибежите последним или не успеете то вы умрёте. Чтобы понять где нужная комната просто посмотрите где находится ваше единственное задание.");
			RulesTextHitman = MMPuLConfig.GetString("RulesTextHitman", "Правила режима Хитман:\n\nУ каждого игрока есть цель (на вашем экране она красная). Убейте свою цель, чтобы получить её цель. Если убьёте не того — вы умрёте. Побеждает последний выживший, а если время вышло — все выжившие.");
		}
		
		private static void SaveGameSettings()
		{
			MMPuLConfig.SetBool("hideDebug", hideDebug);
			MMPuLConfig.SetFloat("alpha", alpha);
			MMPuLConfig.SetBool("menuRgb", menuRgb);
			MMPuLConfig.SetBool("menuRemoveBox", menuRemoveBox);
			MMPuLConfig.SetInt("ChanceofDeath", ChanceofDeath);
			MMPuLConfig.SetInt("mmpulverHue", mmpulverHue);
			MMPuLConfig.SetBool("disabledChatWinText", disabledChatWinText);
			MMPuLConfig.SetBool("AllowColorCommand", AllowColorCommand);
			MMPuLConfig.SetBool("AllowColorFortegreen", AllowColorFortegreen);
			MMPuLConfig.SetBool("unlockmmpulverHue", unlockmmpulverHue);
			if (Application.isMobilePlatform)
			{
				MMPuLConfig.SetBool("mobilebuttonHide", mobilebuttonHide);
				MMPuLConfig.SetBool("mobilebuttonRGB", mobilebuttonRGB);
				MMPuLConfig.SetFloat("mobilebuttonSizeMulti", mobilebuttonSizeMulti);
				MMPuLConfig.SetFloat("mobilebuttonOffset", mobilebuttonOffset);
				MMPuLConfig.SetFloat("mobilebuttonHeight", mobilebuttonHeight);
			}
			// Стандартный режим
			MMPuLConfig.SetBool("MoreImpsMode", MoreImpsMode);
			MMPuLConfig.SetInt("impcount", impcount);

			MMPuLConfig.SetBool("ChaosMode", ChaosMode);
			MMPuLConfig.SetFloat("ChaosInterval", ChaosInterval);

			MMPuLConfig.SetBool("SSPartyMode", SSPartyMode);
			MMPuLConfig.SetBool("SSPartyEveryMode", SSPartyEveryMode);
			MMPuLConfig.SetBool("SSPartySwapMode", SSPartySwapMode);

			// Мини-игры
			MMPuLConfig.SetBool("SameTasks", SameTasks);
			MMPuLConfig.SetBool("MiniGameClone", MiniGameClone);
			MMPuLConfig.SetInt("MiniGameCloneMaxFails", MiniGameCloneMaxFails);
			MMPuLConfig.SetBool("MiniGameSchool", MiniGameSchool);
			MMPuLConfig.SetInt("MiniGameSchoolMaxFails", MiniGameSchoolMaxFails);

			// Зомби режим
			MMPuLConfig.SetBool("ZombieSpawnImmediately", ZombieSpawnImmediately);
			MMPuLConfig.SetFloat("InfectionDistance", InfectionDistance);
			MMPuLConfig.SetFloat("ZombieMatchDuration", ZombieMatchDuration);
			MMPuLConfig.SetFloat("ZombieSpeedSetting", ZombieSpeedSetting);
			MMPuLConfig.SetFloat("ZombieVisionSetting", ZombieVisionSetting);

			// Горячая картошка
			MMPuLConfig.SetFloat("PotatoTransferDistance", PotatoTransferDistance);
			MMPuLConfig.SetFloat("PotatoDetonationTime", PotatoDetonationTime);
			MMPuLConfig.SetFloat("PotatoTransferCooldown", PotatoTransferCooldown);
			MMPuLConfig.SetFloat("PotatoMatchDuration", PotatoMatchDuration);

			// Заморозки
			MMPuLConfig.SetFloat("FreezeDistance", FreezeDistance);
			MMPuLConfig.SetFloat("FreezeDeathTime", FreezeDeathTime);
			MMPuLConfig.SetFloat("TaggerFreezeCooldown", TaggerFreezeCooldown);
			MMPuLConfig.SetFloat("CrewUnfreezeCooldown", CrewUnfreezeCooldown);
			MMPuLConfig.SetFloat("FreezeMatchDuration", FreezeMatchDuration);
			MMPuLConfig.SetInt("TaggerCount", TaggerCount);
			MMPuLConfig.SetFloat("TaggerSpeedMod", TaggerSpeedMod);

			// Светофор
			MMPuLConfig.SetBool("_trafficOnlyOne", _trafficOnlyOne);
			MMPuLConfig.SetFloat("TrafficGreenDuration", TrafficGreenDuration);
			MMPuLConfig.SetFloat("TrafficYellowDuration", TrafficYellowDuration);
			MMPuLConfig.SetFloat("TrafficRedDuration", TrafficRedDuration);
			MMPuLConfig.SetFloat("TrafficMatchDuration", TrafficMatchDuration);

			//ffa
			MMPuLConfig.SetBool("teamFFA", teamFFA);
			MMPuLConfig.SetInt("selectedTeamsFFA", selectedTeamsFFA);

			// Копы и преступники
			MMPuLConfig.SetFloat("CopsCatchDistance", CopsCatchDistance);
			MMPuLConfig.SetFloat("CopsCatchCooldownDuration", CopsCatchCooldownDuration);
			MMPuLConfig.SetInt("CopsCount", CopsCount);
			MMPuLConfig.SetFloat("CopsMatchDuration", CopsMatchDuration);

			// Забег на скорость
			MMPuLConfig.SetFloat("RoomRushTimer", RoomRushTimer);
			
			MMPuLConfig.SetFloat("hitmanMatchDuration", hitmanMatchDuration);
			
			MMPuLConfig.SetString("RulesTextClassic", RulesTextClassic);
			MMPuLConfig.SetString("RulesTextClassicHnS", RulesTextClassicHnS);
			MMPuLConfig.SetString("RulesTextClassicChaos", RulesTextClassicChaos);
			MMPuLConfig.SetString("RulesTextClassicSSParty", RulesTextClassicSSParty);
			MMPuLConfig.SetString("RulesTextMiniGameClone", RulesTextMiniGameClone);
			MMPuLConfig.SetString("RulesTextMiniGameSchool", RulesTextMiniGameSchool);
			MMPuLConfig.SetString("RulesTextZombie", RulesTextZombie);
			MMPuLConfig.SetString("RulesTextHotPotato", RulesTextHotPotato);
			MMPuLConfig.SetString("RulesTextFreezeTag", RulesTextFreezeTag);
			MMPuLConfig.SetString("RulesTextTraffic", RulesTextTraffic);
			MMPuLConfig.SetString("RulesTextFFA", RulesTextFFA);
			MMPuLConfig.SetString("RulesTextCNR", RulesTextCNR);
			MMPuLConfig.SetString("RulesTextRoomRush", RulesTextRoomRush);
			MMPuLConfig.SetString("RulesTextHitman", RulesTextHitman);
			
			// Записываем всё в файл
			MMPuLConfig.Save();
		}

		
        public class MMPuLGUI : MonoBehaviour
        {
            // bool isGameStarted = AmongUsClient.Instance != null && AmongUsClient.Instance.GameState == AmongUsClient.GameStates.Started;
			private Rect _windowRect = new Rect(30, 30, 500, 350);
			public MMPuLGUI(IntPtr ptr) : base(ptr) { } 
			private Vector2 scrollPos;
			private Vector2 scrollPos2;
			private bool InSettings = false;
			private const float SendCooldown = 10f;
			private byte menuHue = 0;
			private bool moveMobileButton = false;
			private bool isDraggingMobileButton = false;
			private Vector2 mobileButtonDragOffset;
			private Color color = new Color(1f, 1f, 1f);
			
            private void OnGUI()
            {
				menuHue++;
				if (Application.isMobilePlatform && !mobilebuttonHide)
				{
					Rect buttonRect = new Rect(mobilebuttonOffset,mobilebuttonHeight,80 * mobilebuttonSizeMulti,30 * mobilebuttonSizeMulti);
					Event e = Event.current;

					if (moveMobileButton)
					{
						if (e.type == EventType.MouseDown && buttonRect.Contains(e.mousePosition))
						{
							isDraggingMobileButton = true;
							mobileButtonDragOffset = e.mousePosition - new Vector2(buttonRect.x, buttonRect.y);
							e.Use();
						}
						
						if (isDraggingMobileButton && e.type == EventType.MouseDrag)
						{
							mobilebuttonOffset = e.mousePosition.x - mobileButtonDragOffset.x;
							mobilebuttonHeight = e.mousePosition.y - mobileButtonDragOffset.y;
							mobilebuttonOffset = Mathf.Clamp(mobilebuttonOffset, 0, Screen.width - 80);
							mobilebuttonHeight = Mathf.Clamp(mobilebuttonHeight, 0, Screen.height - 30);
							e.Use();
						}
						
						if (e.type == EventType.MouseUp) isDraggingMobileButton = false; 
					}

					if (mobilebuttonRGB)
					{
						if (moveMobileButton) 
								GUI.Button(buttonRect,
								$"<size={(int)(9 * mobilebuttonSizeMulti)}px>" +
								$"<color=#{HueToHex((byte)menuHue)}>П</color>" +
								$"<color=#{HueToHex((byte)(menuHue + 5))}>Е</color>" +
								$"<color=#{HueToHex((byte)(menuHue + 10))}>P</color>" +
								$"<color=#{HueToHex((byte)(menuHue + 15))}>Е</color>" +
								$"<color=#{HueToHex((byte)(menuHue + 20))}>М</color>" +
								$"<color=#{HueToHex((byte)(menuHue + 25))}>Е</color>" +
								$"<color=#{HueToHex((byte)(menuHue + 30))}>Щ</color>" +
								$"<color=#{HueToHex((byte)(menuHue + 35))}>ЕН</color>" +
								$"<color=#{HueToHex((byte)(menuHue + 40))}>ИЕ</color>" +
								$"</size>"); 
						else if (GUI.Button(buttonRect,
								$"<size={(int)(10 * mobilebuttonSizeMulti)}px>" +
								$"<color=#{HueToHex((byte)menuHue)}>M</color>" +
								$"<color=#{HueToHex((byte)(menuHue + 5))}>M</color>" +
								$"<color=#{HueToHex((byte)(menuHue + 10))}>P</color>" +
								$"<color=#{HueToHex((byte)(menuHue + 15))}>u</color>" +
								$"<color=#{HueToHex((byte)(menuHue + 20))}>L</color>" +
								$" <color=#{HueToHex((byte)(menuHue + 25))}>м</color>" +
								$"<color=#{HueToHex((byte)(menuHue + 30))}>е</color>" +
								$"<color=#{HueToHex((byte)(menuHue + 35))}>н</color>" +
								$"<color=#{HueToHex((byte)(menuHue + 40))}>ю</color>" +
								$"</size>")) ShowMenu = !ShowMenu;
					}
					else
					{
						if (moveMobileButton) GUI.Button(buttonRect, $"<size={(int)(9 * mobilebuttonSizeMulti)}px>ПЕРЕМЕЩЕНИЕ</size>"); 
						else if (GUI.Button(buttonRect, $"<size={(int)(10 * mobilebuttonSizeMulti)}px>MMPuL меню</size>")) ShowMenu = !ShowMenu;
					}
				}
                if (!ShowMenu) return;
				
				if (menuRgb) color = Color.HSVToRGB(menuHue / 255f, 1f, 1f);
				else color = new Color(1f, 1f, 1f);
				color.a = alpha;
				GUI.backgroundColor = color;
                _windowRect = GUI.Window(676767, _windowRect, (GUI.WindowFunction)DrawWindow, $"MMPuL {mmpulver} by @hostmods");
            }
			
			private void DrawWindow(int id)
			{
				if (!menuRemoveBox) GUILayout.BeginVertical(GUI.skin.box);
				else GUILayout.BeginVertical();
				GUILayout.BeginHorizontal();
				if (!InSettings)
				{
					GUILayout.Label("\n    <b><size=16px>Выбор режима</size></b>");
				}
				else
				{
					GUILayout.Label("\n    <b><size=16px>Настройки</size></b>");
				}
				
				GUILayout.FlexibleSpace();
				if (GUILayout.Button(InSettings ? "Режимы" : "Настройки", GUILayout.Width(75), GUILayout.Height(25))) {InSettings = !InSettings;}
				if (GUILayout.Button("╳", GUILayout.Width(25), GUILayout.Height(25))) {ShowMenu = false; moveMobileButton = false;}
				GUILayout.EndHorizontal();
				GUILayout.Space(20);
				GUILayout.EndVertical();
				
				GUILayout.BeginHorizontal();
				if (!menuRemoveBox) GUILayout.BeginVertical(GUI.skin.box);
				else GUILayout.BeginVertical();
				scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.Width(120));
				if (!InSettings)
				{
					bool can = true;
					try {
						bool can0 = AmongUsClient.Instance.AmHost || !AmongUsClient.Instance.IsInGame;
						can = !AmongUsClient.Instance.IsGameStarted && can0; } catch {}
					if (GUILayout.Button("<size=10px>Стандартный</size>") && can) {GameModeTab = 1; Coroutines.Instance.RpcGM();}
					if (GUILayout.Button("<size=10px>Мини-игры</size>") && can) {GameModeTab = 2; Coroutines.Instance.RpcGM();}
					if (GUILayout.Button("<size=10px>Зомби</size>") && can) {GameModeTab = 3; Coroutines.Instance.RpcGM();}
					if (GUILayout.Button("<size=10px>Картошка</size>") && can) {GameModeTab = 4; Coroutines.Instance.RpcGM();}
					if (GUILayout.Button("<size=10px>Заморозки</size>") && can) {GameModeTab = 5; Coroutines.Instance.RpcGM();}
					if (GUILayout.Button("<size=10px>Светофор</size>") && can) {GameModeTab = 6; Coroutines.Instance.RpcGM();}
					if (GUILayout.Button("<size=10px>ФФА</size>") && can) {GameModeTab = 7; Coroutines.Instance.RpcGM();}
					if (GUILayout.Button("<size=10px>Копы&Робберс</size>") && can) {GameModeTab = 8; Coroutines.Instance.RpcGM();}
					if (GUILayout.Button("<size=10px>Забег</size>") && can) {GameModeTab = 9; Coroutines.Instance.RpcGM();}
					if (GUILayout.Button("<size=10px>Хитман</size>") && can) {GameModeTab = 10; Coroutines.Instance.RpcGM();}
				}
				else
				{
					if (GUILayout.Button("<size=10px>Окно</size>")) {SettingTab = 1;}
					if (GUILayout.Button("<size=10px>Игра</size>")) {SettingTab = 2;}
					if (GUILayout.Button("<size=10px>Прочее</size>")) {SettingTab = 3;}
				}
				GUILayout.EndScrollView();
				GUILayout.EndVertical();
				
				GUILayout.FlexibleSpace();
				
				if (!menuRemoveBox) GUILayout.BeginVertical(GUI.skin.box);
				else GUILayout.BeginVertical();
				scrollPos2 = GUILayout.BeginScrollView(scrollPos2, GUILayout.Width(340)); 
				if (!InSettings)
				{
					switch (GameModeTab)
					{
						case 1:
							GUILayout.Label("<b>Стандартный Режим</b>");
							GUILayout.Space(10);
							MoreImpsMode = GUILayout.Toggle(MoreImpsMode, "Кастомное количество предателей");
							if (MoreImpsMode)
							{
								GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
								GUILayout.Label($"Количество предателей: {impcount:F0}");
								impcount = Mathf.RoundToInt(GUILayout.HorizontalSlider(impcount, 1f, 15f));
								GUILayout.EndVertical(); GUILayout.EndHorizontal();
							}
							ChaosMode = GUILayout.Toggle(ChaosMode, "Хаос режим");
							if (ChaosMode)
							{
								GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
								GUILayout.Label($"Между случайными событиями: {ChaosInterval:F1}s");
								ChaosInterval = Mathf.Round(GUILayout.HorizontalSlider(ChaosInterval, 0.5f, 15f) / 0.5f) * 0.5f;
								GUILayout.EndVertical(); GUILayout.EndHorizontal();
							}
							SSPartyMode = GUILayout.Toggle(SSPartyMode, "Морф Вечеринка");
							if (SSPartyMode)
							{
								GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
								SSPartyEveryMode = GUILayout.Toggle(SSPartyEveryMode, "Менять каждый раунд");
								SSPartySwapMode = GUILayout.Toggle(SSPartySwapMode, "Свап режим (Все меняются обликом)");
								if (!SSPartySwapMode)
								{
									try
									{
										var AllPC = PlayerControl.AllPlayerControls;
										if (selectedPlayer == 0)
										{
											GUILayout.Label("Игрок: Случайный");
										}
										else
										{
											PlayerControl player = AllPC[selectedPlayer - 1];
											GUILayout.Label($"Игрок: {player.Data.PlayerName}");
										}
										selectedPlayer = Mathf.RoundToInt(GUILayout.HorizontalSlider(selectedPlayer, 0, AllPC.Count));
									}
									catch {selectedPlayer = 0;}
								}
								GUILayout.EndVertical(); GUILayout.EndHorizontal();
							}
							break;

						case 2:
							GUILayout.Label("<b>Мини-игры</b>");
							GUILayout.Space(10);
							SameTasks = GUILayout.Toggle(SameTasks, "У всех одинаковые задания");
							MiniGameClone = GUILayout.Toggle(MiniGameClone, "Мини-игра \"Клон\"");
							if (MiniGameClone)
							{
								GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
								MiniGameSchool = false;
								GUILayout.Label($"Максимальное кол-во ошибок: {MiniGameCloneMaxFails:F0}");
								MiniGameCloneMaxFails = Mathf.RoundToInt(GUILayout.HorizontalSlider(MiniGameCloneMaxFails, 0f, 5f));
								GUILayout.EndVertical(); GUILayout.EndHorizontal();
							}
							MiniGameSchool = GUILayout.Toggle(MiniGameSchool, "Мини-игра \"Школа\"");
							if (MiniGameSchool)
							{
								GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
								MiniGameClone = false;
								GUILayout.Label($"Максимальное кол-во ошибок: {MiniGameSchoolMaxFails:F0}");
								MiniGameSchoolMaxFails = Mathf.RoundToInt(GUILayout.HorizontalSlider(MiniGameSchoolMaxFails, 0f, 5f));
								GUILayout.EndVertical(); GUILayout.EndHorizontal();
							}
							break;

						case 3:
							GUILayout.Label("<b>Зомби Режим</b>");
							GUILayout.Space(10);
							ZombieSpawnImmediately = GUILayout.Toggle(ZombieSpawnImmediately, "Зомби спавнится сразу");
							GUILayout.Label($"Дистанция заражения: {InfectionDistance:F1}m");
							InfectionDistance = GUILayout.HorizontalSlider(InfectionDistance, 0.5f, 1.5f);
							
							GUILayout.Label($"Авто-победа мирных: {ZombieMatchDuration:F0}s");
							ZombieMatchDuration = GUILayout.HorizontalSlider(ZombieMatchDuration, 30f, 120f);
							
							GUILayout.Label($"Скорость для Зомби: {ZombieSpeedSetting:F2}x");
							float rawSpeedValue = GUILayout.HorizontalSlider(ZombieSpeedSetting, 0.50f, 3.00f);
							ZombieSpeedSetting = Mathf.Round(rawSpeedValue / 0.05f) * 0.05f;
							
							GUILayout.Label($"Зрение для Зомби: {ZombieVisionSetting:F2}x");
							float rawVisionValue = GUILayout.HorizontalSlider(ZombieVisionSetting, 0.10f, 2.00f);
							ZombieVisionSetting = Mathf.Round(rawVisionValue / 0.05f) * 0.05f;
							break;
							
						case 4:
							GUILayout.Label("<b>Горячая картошка</b>");
							GUILayout.Space(10);
							
							GUILayout.Label($"Дистанция передачи: {PotatoTransferDistance:F1}m");
							PotatoTransferDistance = GUILayout.HorizontalSlider(PotatoTransferDistance, 0.5f, 1.5f);

							GUILayout.Label($"Время взрыва картошки: {PotatoDetonationTime:F0}s");
							PotatoDetonationTime = GUILayout.HorizontalSlider(PotatoDetonationTime, 5f, 45f);
							PotatoDetonationTime = Mathf.Round(PotatoDetonationTime);

							GUILayout.Label($"Задержка передачи: {PotatoTransferCooldown:F2}s");
							float rawCd = GUILayout.HorizontalSlider(PotatoTransferCooldown, 0.75f, 1.5f);
							PotatoTransferCooldown = Mathf.Round(rawCd / 0.05f) * 0.05f;

							GUILayout.Label($"Длительность матча: {PotatoMatchDuration:F0}s");
							PotatoMatchDuration = GUILayout.HorizontalSlider(PotatoMatchDuration, 60f, 300f);
							PotatoMatchDuration = Mathf.Round(PotatoMatchDuration / 10f) * 10f; // Шаг 10 секунд
							break;
							
						case 5:
							GUILayout.Label("<b>Заморозки</b>");
							GUILayout.Space(10);
							
							/* bool isHideNSeek = false;
							if (GameManager.Instance != null && GameManager.Instance.LogicOptions != null && GameManager.Instance.LogicOptions.currentGameOptions != null)
							{
								var gMode = GameManager.Instance.LogicOptions.currentGameOptions.GameMode;
								if (gMode == GameModes.HideNSeek || gMode == GameModes.SeekFools) isHideNSeek = true;
							}

							if (!isHideNSeek)
							{
								GUILayout.Label("<b>Режим Заморозки работает только\nв режиме ПРЯТОК (Hide & Seek)!</b>");
							} */
							GUILayout.Label($"Дистанция контакта: {FreezeDistance:F1}m");
							FreezeDistance = GUILayout.HorizontalSlider(FreezeDistance, 0.5f, 1.5f);

							GUILayout.Label($"Время до смерти во льду: {FreezeDeathTime:F0}s");
							FreezeDeathTime = Mathf.Round(GUILayout.HorizontalSlider(FreezeDeathTime, 5f, 30f));

							GUILayout.Label($"Кд заморозки (Таггер): {TaggerFreezeCooldown:F2}s");
							float rawTaggerCd = GUILayout.HorizontalSlider(TaggerFreezeCooldown, 0.5f, 5.0f);
							TaggerFreezeCooldown = Mathf.Round(rawTaggerCd / 0.05f) * 0.05f;

							GUILayout.Label($"Кд разморозки (Мирный): {CrewUnfreezeCooldown:F2}s");
							float rawCrewCd = GUILayout.HorizontalSlider(CrewUnfreezeCooldown, 0.5f, 5.0f);
							CrewUnfreezeCooldown = Mathf.Round(rawCrewCd / 0.05f) * 0.05f;

							GUILayout.Label($"Длительность матча: {FreezeMatchDuration:F0}s");
							FreezeMatchDuration = Mathf.Round(GUILayout.HorizontalSlider(FreezeMatchDuration, 60f, 300f) / 10f) * 10f;

							GUILayout.Label($"Количество Таггеров: {TaggerCount}");
							TaggerCount = Mathf.RoundToInt(GUILayout.HorizontalSlider(TaggerCount, 1f, 3f));

							GUILayout.Label($"Скорость Таггеров: {TaggerSpeedMod:F2}x (множитель)");
							float rawSpeed = GUILayout.HorizontalSlider(TaggerSpeedMod, 1.00f, 2.00f);
							TaggerSpeedMod = Mathf.Round(rawSpeed / 0.05f) * 0.05f;
							break;
							
						case 6:
							GUILayout.Label("<b>Светофор</b>");
							GUILayout.Space(10);
							// 1. Время зеленого света (Шаг: 1)
							_trafficOnlyOne = GUILayout.Toggle(_trafficOnlyOne, "Побеждает первый выполнивший задания");
							SameTasks = GUILayout.Toggle(SameTasks, "У всех одинаковые задания");
							GUILayout.Label($"Время зеленого света: {TrafficGreenDuration:F0}s");
							TrafficGreenDuration = Mathf.Round(GUILayout.HorizontalSlider(TrafficGreenDuration, 3f, 20f));

							// 2. Время желтого света (Шаг: 0.05)
							GUILayout.Label($"Время желтого света: {TrafficYellowDuration:F2}s");
							float rawYellow = GUILayout.HorizontalSlider(TrafficYellowDuration, 0.25f, 2.00f);
							TrafficYellowDuration = Mathf.Round(rawYellow / 0.05f) * 0.05f;
							
							// 3. Время красного света (Шаг: 1)
							GUILayout.Label($"Время красного света: {TrafficRedDuration:F0}s");
							TrafficRedDuration = Mathf.Round(GUILayout.HorizontalSlider(TrafficRedDuration, 3f, 20f));
							
							GUILayout.Label($"Длительность матча: {TrafficMatchDuration:F0}s");
							TrafficMatchDuration = GUILayout.HorizontalSlider(TrafficMatchDuration, 60f, 300f);
							TrafficMatchDuration = Mathf.Round(TrafficMatchDuration / 10f) * 10f; // Шаг 10 секунд
							break;
							
						case 7:
							GUILayout.Label("<b>Все Против Всех</b>");
							GUILayout.Space(10);
							teamFFA = GUILayout.Toggle(teamFFA, "Командный ФФА");
							if (teamFFA)
							{
								GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
								int plrs = 15;
								try {plrs = PlayerControl.AllPlayerControls.Count;} catch {}
								var (minTeams, maxTeams, strTeams, _) = GetTeamDistribution(selectedTeamsFFA, plrs);
								GUILayout.Label($"{selectedTeamsFFA} Командs: {strTeams}");
								selectedTeamsFFA = Math.Min(selectedTeamsFFA, maxTeams);
								selectedTeamsFFA = (byte)GUILayout.HorizontalSlider(selectedTeamsFFA, minTeams, maxTeams);
								GUILayout.EndVertical(); GUILayout.EndHorizontal();
							}
							break;
							
						case 8:
							GUILayout.Label("<b>Копы И Приступники</b>");
							GUILayout.Space(10);
							/* bool isHideNSeek2 = false;
							if (GameManager.Instance != null && GameManager.Instance.LogicOptions != null && GameManager.Instance.LogicOptions.currentGameOptions != null)
							{
								var gMode2 = GameManager.Instance.LogicOptions.currentGameOptions.GameMode;
								if (gMode2 == GameModes.HideNSeek || gMode2 == GameModes.SeekFools) isHideNSeek2 = true;
							}

							if (!isHideNSeek2)
							{
								GUILayout.Label("<b>Режим Копы и Преступник работает только\nв режиме ПРЯТОК (Hide & Seek)!</b>");
							} */
							SameTasks = GUILayout.Toggle(SameTasks, "У всех одинаковые задания");
							GUILayout.Label($"Дистанция поимки: {CopsCatchDistance:F1}m");
							CopsCatchDistance = GUILayout.HorizontalSlider(CopsCatchDistance, 0.5f, 1.5f);
							
							GUILayout.Label($"Перезарядка поимки: {CopsCatchCooldownDuration:F1}s");
							CopsCatchCooldownDuration = Mathf.Round(GUILayout.HorizontalSlider(CopsCatchCooldownDuration, 0.5f, 2f) / 0.1f) * 0.1f;
							
							GUILayout.Label($"Количество копов: {CopsCount}");
							CopsCount = Mathf.RoundToInt(GUILayout.HorizontalSlider(CopsCount, 1f, 3f));
							
							GUILayout.Label($"Длительность матча: {CopsMatchDuration:F0}s");
							CopsMatchDuration = Mathf.Round(GUILayout.HorizontalSlider(CopsMatchDuration, 60f, 300f) / 10f) * 10f;
							break;
						
						case 9:
							GUILayout.Label("<b>Забег На Скорость</b>");
							GUILayout.Space(10);
							GUILayout.Label($"Время на то чтобы добежать до комнаты: {RoomRushTimer}s");
							RoomRushTimer = Mathf.RoundToInt(GUILayout.HorizontalSlider(RoomRushTimer, 10f, 45f));
							break;
						
						case 10:
							GUILayout.Label("<b>Хитман</b>");
							GUILayout.Space(10);
							GUILayout.Label($"Длительность матча: {hitmanMatchDuration}s");
							hitmanMatchDuration = Mathf.Round(GUILayout.HorizontalSlider(hitmanMatchDuration, 60f, 300f) / 10f) * 10f;
							break;

						default:
							break;
					}
				}
				else 
				{
					switch (SettingTab)
					{
						case 1:
							GUILayout.Label("<b>Настройки окна</b>");
							GUILayout.Space(10);
							GUILayout.Label("Прозрачность окна: " + alpha);
							alpha = GUILayout.HorizontalSlider(alpha, 0f, 1f);
							menuRgb = GUILayout.Toggle(menuRgb, "RGB Подсветка (+67 фпс)");
							menuRemoveBox = GUILayout.Toggle(menuRemoveBox, "Убрать квадартки вот эти зади");
							GUILayout.Space(10);
							if (Application.isMobilePlatform)
							{
								GUILayout.Label("Настройка кнопки для открытися меню");
								mobilebuttonHide = GUILayout.Toggle(mobilebuttonHide, mobilebuttonHide ? "Показать кнопку\r\n(открыть меню можно тремя пальцами)" : "Спрятать кнопку");
								if (!mobilebuttonHide)
								{
									GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
									mobilebuttonRGB = GUILayout.Toggle(mobilebuttonRGB, "RGB подсветка кнопки");
									moveMobileButton = GUILayout.Toggle(moveMobileButton, "Перемещать кнопку пальцем");
									GUILayout.Label($"Размер кнопки: {mobilebuttonSizeMulti:F2}x");
									mobilebuttonSizeMulti = GUILayout.HorizontalSlider(mobilebuttonSizeMulti, 0.8f, 3f);
									GUILayout.Label($"Отступ от края: {mobilebuttonOffset:F1}px");
									mobilebuttonOffset = Math.Min(mobilebuttonOffset, Screen.width - 80 * mobilebuttonSizeMulti);
									mobilebuttonOffset = GUILayout.HorizontalSlider(mobilebuttonOffset, 0f, Screen.width - 80 * mobilebuttonSizeMulti);
									GUILayout.Label($"Высота позиции: {mobilebuttonHeight:F1}px");
									mobilebuttonHeight = Math.Min(mobilebuttonHeight, Screen.height - 30 * mobilebuttonSizeMulti);
									mobilebuttonHeight = GUILayout.HorizontalSlider(mobilebuttonHeight, 0f, Screen.height - 30 * mobilebuttonSizeMulti);
									GUILayout.EndVertical(); GUILayout.EndHorizontal();
								}
							}
							break;

						case 2:
							GUILayout.Label("<b>Настройки игры</b>");
							GUILayout.Space(10);
							GUILayout.BeginHorizontal();
							if (GUILayout.Button("<b>Начать игру</b>"))
							{
								if (AmongUsClient.Instance.AmHost && AmongUsClient.Instance.GameState == InnerNetClient.GameStates.Joined)
								{
									AmongUsClient.Instance.SendStartGame();
								}
							}
							if (GUILayout.Button("<b>Закончить игру</b>"))
							{
								_zombieGameActive = false;
								_potatoGameActive = false;
								_freezeTagGameActive = false;
								_trafficGameActive = false;
								_copsGameActive = false;
								GameManager.Instance.RpcEndGame(GameOverReason.ImpostorDisconnect, false);
							}
							GUILayout.EndHorizontal();
							GUILayout.Space(5);
							GUILayout.Label($"Шанс смерти при использовании лестницы: {ChanceofDeath}%");
							ChanceofDeath = Mathf.RoundToInt(GUILayout.HorizontalSlider(ChanceofDeath, 0, 100));
							NoImpLadderDChance = GUILayout.Toggle(NoImpLadderDChance, "Предатели тоже могут умереть от лестницы");
							GUILayout.Space(5);
							AllowColorCommand = GUILayout.Toggle(AllowColorCommand, "Разрешить всем использовать /color");
							AllowColorFortegreen = GUILayout.Toggle(AllowColorFortegreen, "Разрешить фортегрин в /color");
							GUILayout.Space(5);
							bool newFlipSkeld = GUILayout.Toggle(flipSkeld, "Перевернуть карту The Skeld");

							if (newFlipSkeld != flipSkeld)
							{
								flipSkeld = newFlipSkeld;
								if (AmongUsClient.Instance != null) {
									var prefabs = AmongUsClient.Instance.ShipPrefabs;
									AssetReference temp = prefabs[0];
									prefabs[0] = prefabs[3];
									prefabs[3] = temp; }
							}
							break;

						case 3:
							GUILayout.Label("<b>Настройки прочее</b>");
							GUILayout.Space(10);
							GUILayout.Label("Дебаг инфо");
							hideDebug = GUILayout.Toggle(hideDebug, "Скрыть дебаг инфо");
							if (!hideDebug) {
								try {
								if (PlayerControl.LocalPlayer != null) 
								{
									GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
									GUILayout.Label($"{PlayerControl.LocalPlayer.Data.PlayerName}: {IsPlayerInRoom(PlayerControl.LocalPlayer)}");
									GUILayout.Label($"{PlayerControl.LocalPlayer.Data.PlayerName}: {HostRoom1SAgo()}");
									GUILayout.Label($"{PlayerControl.LocalPlayer.Data.PlayerName}: {PlayerControl.LocalPlayer.GetTruePosition()}");
									GUILayout.Label($"{PlayerControl.LocalPlayer.Data.PlayerName}: {HostPos1SAgo()}");
									GUILayout.Label($"{PlayerControl.LocalPlayer.Data.PlayerName}: {string.Join(", ", PlayerRooms(PlayerControl.LocalPlayer).Select(room => room.RoomId))}");
									GUILayout.EndVertical(); GUILayout.EndHorizontal();
								}
								}
								catch {}
								GUILayout.BeginHorizontal(); GUILayout.Space(20); GUILayout.BeginVertical();
								GUILayout.Label($"hue:{mmpulverHue} hueLast:{mmpulverHueLast}");
								GUILayout.EndVertical(); GUILayout.EndHorizontal();
							}
							GUILayout.Space(10);
							GUILayout.Label("Сохранение настроек режимов и прочее");
							if (GUILayout.Button("<b>Сохранить настройки</b>"))
							{
								SaveGameSettings();
							}
							var host = AmongUsClient.Instance.GetHost();
							if (GUILayout.Button(nextSendTime < Time.time ? "<b>Отправить в чат правила выбранного режима</b>" : $"<b>{nextSendTime - Time.time:F1}</b>") && Time.time >= nextSendTime && host != null && playerVersions.ContainsKey(host.Character?.PlayerId ?? byte.MaxValue))
							{
								nextSendTime = Time.time + SendCooldown;
								SendGMRules();
							}
							if (GUILayout.Button(nextSendTime < Time.time ? "<b>Отправить в чат настры выбранного режима</b>" : $"<b>{nextSendTime - Time.time:F1}</b>") && Time.time >= nextSendTime && AmongUsClient.Instance.AmHost)
							{
								nextSendTime = Time.time + SendCooldown;
								SendGMSettings();
							}
							disabledChatWinText = GUILayout.Toggle(disabledChatWinText, "Отключить отправку победителей в чат");
							GUILayout.Space(10);
							GUILayout.Label("Отображение вашей версии мода для других");
							GUILayout.Space(5);
							if (mmpulverHue == mmpulverHueLast) GUILayout.Label($"Выбранный цвет: <color=#{HueToHex(mmpulverHue)}>MMPuL {mmpulver}</color>");
							else GUILayout.Label($"Выбранный цвет: <color=#{HueToHex(mmpulverHue)}>MMPuL {mmpulver}</color>*");
							if (unlockmmpulverHue) mmpulverHue = (byte)Mathf.Round(GUILayout.HorizontalSlider(mmpulverHue, 0f, 255f));
							else mmpulverHue = (byte)Math.Min(Mathf.Round(GUILayout.HorizontalSlider(mmpulverHue, 0f, 255f) / 10f) * 10f, 255f);
							if (!AmongUsClient.Instance.IsInGame) mmpulverHueLast = mmpulverHue;
							unlockmmpulverHue = GUILayout.Toggle(unlockmmpulverHue, "Тонкая настройка цвета");
							break;

						default:
							GUILayout.Label("<b>Неизвестный режим</b>");
							GUILayout.Space(10);
							GUILayout.Label($"ID режима: {GameModeTab}");
							break;
					}
				}
				GUILayout.EndScrollView();
				GUILayout.EndVertical();
				GUILayout.EndHorizontal();
				
				GUI.DragWindow();
			}
			
			Texture2D MakeTex(int width, int height, Color col)
			{
				Color[] pix = new Color[width * height];
				for (int i = 0; i < pix.Length; i++)
					pix[i] = col;

				Texture2D result = new Texture2D(width, height);
				result.SetPixels(pix);
				result.Apply();
				return result;
			}
        }
		
		public static readonly HashSet<(byte Map, SystemTypes Room)> Hallways = new()
		{
			(1, SystemTypes.Decontamination),
			(1, SystemTypes.Balcony),
			(2, SystemTypes.Dropship),
			(2, SystemTypes.Decontamination2),
			(2, SystemTypes.Decontamination3),
			(4, SystemTypes.HallOfPortraits),
			(5, SystemTypes.UpperEngine),
			(5, SystemTypes.Dropship),
		};
		public static bool IsPlayerInRoom(PlayerControl player)
		{
			if (!player) return false;
			var rooms = PlayerRooms(player);
			if (rooms.Count == 0) return false;
			foreach (var room in rooms)
			{
				if (!room) return false;
				if (room.RoomId is SystemTypes.Hallway) return false;

				if (Hallways.Contains((GameOptionsManager.Instance.CurrentGameOptions.MapId, room.RoomId))) return false;
			}
			return true;
		}
		public static List<PlainShipRoom> PlayerRooms(PlayerControl player)
		{
			var rooms = new List<PlainShipRoom>();
			if (!player) return rooms;
			if (!ShipStatus.Instance) return rooms;
			foreach (var room in ShipStatus.Instance.AllRooms)
			{
				var area = room.roomArea;
				if (!area) continue;
				if (player.Collider.IsTouching(area)) rooms.Add(room);
			}
			return rooms;
		}
		private static bool IsInRange(PlayerControl p1, PlayerControl p2, float maxDistance)
		{
			if (p1 == null || p2 == null) return false;
			if (p1.Data.IsDead || p2.Data.IsDead) return false;

			// Проверяем вентиляции, лестницы и платформы
			if (p1.inVent || p1.onLadder || p1.inMovingPlat ||
				p2.inVent || p2.onLadder || p2.inMovingPlat)
			{
				return false;
			}

			// Определяем позицию для p1: если это мы, берем позицию 1 секунду назад, иначе текущую
			Vector2 pos1;
			if (p1 == PlayerControl.LocalPlayer)
			{
				pos1 = HostPos1SAgo(); // Ваш метод для позиции 1 секунду назад
			}
			else
			{
				pos1 = p1.GetTruePosition();
			}

			// Определяем позицию для p2: если это мы, берем позицию 1 секунду назад, иначе текущую
			Vector2 pos2;
			if (p2 == PlayerControl.LocalPlayer)
			{
				pos2 = HostPos1SAgo(); // Ваш метод для позиции 1 секунду назад
			}
			else
			{
				pos2 = p2.GetTruePosition();
			}
			
			Vector2 vector = pos2 - pos1;
			float magnitude = vector.magnitude;

			// 1. Проверяем расстояние с учетом измененных позиций
			if (magnitude > maxDistance) return false;

			// 2. Проверяем стены через встроенный метод и маску Among Us
			// (луч строится между полученными точками: текущей или старой)
			bool hitWall = PhysicsHelpers.AnyNonTriggersBetween(pos1, vector.normalized, magnitude, Constants.ShipAndObjectsMask);
			if (hitWall)
			{
				return false; // Между точками есть стена
			}

			return true;
		}
		public static Vector2 HostPos1SAgo() {return Coroutines.Instance.GetPosition05SecondsAgo(PlayerControl.LocalPlayer);}
		public static bool HostRoom1SAgo() {return Coroutines.Instance.WasPlayerInRoom05SecondsAgo(PlayerControl.LocalPlayer);}
		
		public static (byte minTeams, byte maxTeams, string strTeams, byte[] teamDistribution) GetTeamDistribution(int selectedTeams, int playerCount)
		{
			// Ограничения
			playerCount = Mathf.Clamp(playerCount, 0, 15);

			byte minTeams = 2;
			byte maxTeams = (byte)Mathf.Clamp(playerCount, 2, 8);

			// Ограничиваем выбранное количество команд
			int teams = Mathf.Clamp(selectedTeams, minTeams, maxTeams);

			// Количество игроков в каждой команде
			byte[] distribution = new byte[teams];

			int basePlayers = playerCount / teams;
			int remainder = playerCount % teams;

			for (int i = 0; i < teams; i++)
			{
				distribution[i] = (byte)(basePlayers + (i < remainder ? 1 : 0));
			}

			// Строка для интерфейса
			string strTeams = string.Join("<size=10px>vs</size>", distribution);

			return (minTeams, maxTeams, strTeams, distribution);
		}
		public static void SendGMSettings()
		{
			string modeSettings;
			switch (GameModeTab)
			{
				case 1:
					modeSettings = "Настройки режима Классический:\n\n";
					if (MoreImpsMode) modeSettings += $"Кастом кол-во предов: {impcount:F0}\n\n";
					if (ChaosMode) modeSettings += $"Интервал случайных событий: {ChaosInterval:F1}s\n\n";
					if (SSPartyMode) modeSettings += $"Морф Вечеринка: {SSPartyMode}\nМенять облик каждый раунд: {SSPartyEveryMode}\nСвап: {SSPartySwapMode}";
					SendChatText(modeSettings, false);
					break;

				case 2:
					modeSettings = "Настройки режима Мини-игры:\n\n";
					if (MiniGameClone) modeSettings += $"Клон: макс кол-во ошибок преда: {MiniGameCloneMaxFails:F0}";
					if (MiniGameSchool) modeSettings += $"Школа: макс кол-во ошибок преда: {MiniGameSchoolMaxFails:F0}";
					modeSettings += $"\n\nОдинаковые задания у всех: {SameTasks}";
					SendChatText(modeSettings, false);
					break;

				case 3:
					modeSettings = "Настройки режима Зомби:\n\n";
					modeSettings += $"Зомби спавнится сразу: {ZombieSpawnImmediately}\n";
					modeSettings += $"Дистанция заражения: {InfectionDistance:F1}m\n";
					modeSettings += $"Авто-победа мирных: {ZombieMatchDuration:F0}s\n";
					modeSettings += $"Скорость для Зомби: {ZombieSpeedSetting:F2}x\n";
					modeSettings += $"Зрение для Зомби: {ZombieVisionSetting:F2}x";
					SendChatText(modeSettings, false);
					break;
					
				case 4:
					modeSettings = "Настройки режима Картошка:\n\n";
					modeSettings += $"Дистанция передачи: {PotatoTransferDistance:F1}m\n";
					modeSettings += $"Время взрыва картошки: {PotatoDetonationTime:F0}s\n";
					modeSettings += $"Задержка передачи: {PotatoTransferCooldown:F2}s\n";
					modeSettings += $"Длительность матча: {PotatoMatchDuration:F0}s";
					SendChatText(modeSettings, false);
					break;
					
				case 5:
					modeSettings = "Настройки режима Заморозки:\n\n";
					modeSettings += $"Дистанция контакта: {FreezeDistance:F1}m\n";
					modeSettings += $"Время до смерти во льду: {FreezeDeathTime:F0}s\n";
					modeSettings += $"Кд заморозки (Таггер): {TaggerFreezeCooldown:F2}s\n";
					modeSettings += $"Кд разморозки (Мирн): {CrewUnfreezeCooldown:F2}s\n";
					modeSettings += $"Длительность матча: {FreezeMatchDuration:F0}s\n";
					modeSettings += $"Количество Таггеров: {TaggerCount}\n";
					modeSettings += $"Скорость Таггеров (множитель): {TaggerSpeedMod:F2}x";
					SendChatText(modeSettings, false);
					break;
					
				case 6:
					modeSettings = "Настройки режима Светофор:\n\n";
					modeSettings += $"Время зеленого света: {TrafficGreenDuration:F0}s\n";
					modeSettings += $"Время желтого света: {TrafficYellowDuration:F2}s\n";
					modeSettings += $"Время красного света: {TrafficRedDuration:F0}s\n";
					modeSettings += $"Длительность матча: {TrafficMatchDuration:F0}s\n";
					modeSettings += $"Побеждает первый выполнивший задания: {_trafficOnlyOne}\n\n";
					modeSettings += $"Одинаковые задания у всех: {SameTasks}";
					SendChatText(modeSettings, false);
					break;
					
				case 7:
					modeSettings = "Настройки режима FFA:\n\n";
					modeSettings += $"Командный ФФА: {teamFFA}\n";
					if (teamFFA) modeSettings += $"Команд: {selectedTeamsFFA}";
					SendChatText(modeSettings, false);
					break;
					
				case 8:
					modeSettings = "Настройки режима Копы и Преступники:\n\n";
					modeSettings += $"Дистанция поимки: {CopsCatchDistance:F1}m\n";
					modeSettings += $"Перезарядка поимки: {CopsCatchCooldownDuration:F1}s\n";
					modeSettings += $"Количество копов: {CopsCount}\n";
					modeSettings += $"Длительность матча: {CopsMatchDuration:F0}s\n\n";
					modeSettings += $"Одинаковые задания у всех: {SameTasks}";
					SendChatText(modeSettings, false);
					break;
				
				case 9:
					modeSettings = "Настройки режима Забег На Скорость:\n\n";
					modeSettings += $"Время на то чтобы добежать до комнаты: {RoomRushTimer}s";
					SendChatText(modeSettings, false);
					break;
				
				case 10:
					modeSettings = "Настройки режима Хитман:\n\n";
					modeSettings += $"Длительность матча: {hitmanMatchDuration:F0}s";
					SendChatText(modeSettings, false);
					break;

				default:
					break;
			}
		}
		public static void SendGMRules()
		{
			switch (GameModeTab)
			{
				case 1:
					if (!ChaosMode && !SSPartyMode) {
						if (GameManager.Instance.LogicOptions.currentGameOptions.GameMode == GameModes.HideNSeek || GameManager.Instance.LogicOptions.currentGameOptions.GameMode == GameModes.SeekFools) SendChatText(RulesTextClassicHnS, true);
						else SendChatText(RulesTextClassic, true);
					}
					if (ChaosMode) SendChatText(RulesTextClassicChaos, true);
					if (SSPartyMode) SendChatText(RulesTextClassicSSParty, true);
					break;
				
				case 2:
					if (MiniGameClone) SendChatText(RulesTextMiniGameClone, true);
					if (MiniGameSchool) SendChatText(RulesTextMiniGameSchool, true);
					break;
				
				case 3:
					SendChatText(RulesTextZombie, true);
					break;
				
				case 4:
					SendChatText(RulesTextHotPotato, true);
					break;
				
				case 5:
					SendChatText(RulesTextFreezeTag, true);
					break;
				
				case 6:
					SendChatText(RulesTextTraffic, true);
					break;
				
				case 7:
					SendChatText(RulesTextFFA, true);
					break;
				
				case 8:
					SendChatText(RulesTextCNR, true);
					break;
				
				case 9:
					SendChatText(RulesTextRoomRush, true);
					break;
				
				case 10:
					SendChatText(RulesTextHitman, true);
					break;
			}
		}
		private static void SendChatText(string text, bool splitBySpaces)
		{
			if (string.IsNullOrEmpty(text))
				return;

			if (PlayerControl.LocalPlayer == null)
				return;

			const int MaxLength = 120;

			// Если цифр больше 6, заменяем все цифры на символы в кружочках
			int digitCount = 0;

			foreach (char c in text)
			{
				if (char.IsDigit(c))
					digitCount++;
			}

			if (digitCount >= 6)
			{
				string normalDigits = "0123456789";
				string circledDigits = "０１２３４５６７８９";

				StringBuilder converted = new StringBuilder(text.Length);

				foreach (char c in text)
				{
					int index = normalDigits.IndexOf(c);

					if (index >= 0)
						converted.Append(circledDigits[index]);
					else
						converted.Append(c);
				}

				text = converted.ToString();
			}

			// Выбираем разделитель
			char separator = splitBySpaces ? ' ' : '\n';

			string[] parts = text.Split(
				new char[] { separator },
				StringSplitOptions.None
			);

			List<string> messages = new List<string>();

			StringBuilder currentMessage = new StringBuilder();

			foreach (string part in parts)
			{
				// Если отдельное слово длиннее лимита,
				// разбиваем его принудительно
				if (part.Length > MaxLength)
				{
					if (currentMessage.Length > 0)
					{
						messages.Add(currentMessage.ToString());
						currentMessage.Clear();
					}

					for (int i = 0; i < part.Length; i += MaxLength)
					{
						int length = Math.Min(MaxLength, part.Length - i);
						messages.Add(part.Substring(i, length));
					}

					continue;
				}

				int additionalLength = part.Length;

				if (currentMessage.Length > 0)
					additionalLength++; // Пробел или перенос строки

				// Проверяем, помещается ли часть в текущее сообщение
				if (currentMessage.Length + additionalLength > MaxLength)
				{
					messages.Add(currentMessage.ToString());
					currentMessage.Clear();
				}

				if (currentMessage.Length > 0)
					currentMessage.Append(separator);

				currentMessage.Append(part);
			}

			// Добавляем остаток
			if (currentMessage.Length > 0)
				messages.Add(currentMessage.ToString());

			// Отправляем сообщения
			foreach (string message in messages)
			{
				PlayerControl.LocalPlayer.RpcSendChat(message);
			}
			PlayerControl.LocalPlayer.RpcSendChat(modifiedLobbyText);
		}
		public static void BuildChatWinText(string impP, string crwP, GM gm, bool teamwin, bool discon)
		{
			ChatWinText = "";
			switch (gm)
			{
				case GM.Classic:
					if (discon) {
						ChatWinText += $"Предатели вышли:\n\nМирные:\n{crwP}\nПредатели:\n{impP}"; }
					else {
						if (teamwin) ChatWinText += $"Предатели победили:\n\nПредатели:\n{impP}\nМирные:\n{crwP}";
						else ChatWinText += $"Мирные победили:\n\nМирные:\n{crwP}\nПредатели:\n{impP}"; }
					break;
				case GM.Zombie:
					if (discon) {
						ChatWinText += $"Зомби вышли:\n\nМирные:\n{crwP}\nЗомби:\n{impP}"; }
					else {
						if (teamwin) ChatWinText += $"Зомби победили:\n\nЗомби:\n{impP}";
						else ChatWinText += $"Мирные победили:\n\nМирные:\n{crwP}\nЗомби:\n{impP}"; }
					break;
				case GM.HotPotato:
					if (teamwin) ChatWinText += $"Итоги Картошки:\n\nПобедитель:\n{impP}\nВзорвались:\n{crwP}";
					break;
				case GM.FreezeTag:
					if (discon) {
						ChatWinText += $"Таггеры вышли:\n\nМирные:\n{crwP}\nТаггеры:\n{impP}"; }
					else {
						if (teamwin) ChatWinText += $"Таггеры победили:\n\nТаггеры:\n{impP}\nМирные:\n{crwP}";
						else ChatWinText += $"Мирные победили:\n\nМирные:\n{crwP}\nТаггеры:\n{impP}"; }
					break;
				case GM.Traffic:
					if (teamwin) ChatWinText += $"Итоги Светофора:\n\nПобедители:\n{impP}\nПроигравшие:\n{crwP}";
					break;
				case GM.FFA:
					if (IsTeamFFAActive) {ChatWinText += $"Итоги командного ФФА:\n\nПобедители:\n{impP}\nПроигравшие:\n{crwP}"; break;}
					if (teamwin) ChatWinText += $"Итоги ФФА:\n\nПобедитель:\n{impP}\nПроигравшие:\n{crwP}";
					break;
				case GM.CNR:
					if (discon) {
						ChatWinText += $"Копы вышли:\n\nПреступники:\n{crwP}\nКопы:\n{impP}"; }
					else {
						if (teamwin) ChatWinText += $"Копы победили:\n\nКопы:\n{impP}\nПреступники:\n{crwP}";
						else ChatWinText += $"Приступники победили:\n\nПреступники:\n{crwP}\nКопы:\n{impP}"; }
					break;
				case GM.RoomRush:
					if (teamwin) ChatWinText += $"Итоги Забега:\n\nПобедитель:\n{impP}\nПроигравшие:\n{crwP}";
					break;
					
				case GM.Hitman:
					if (discon) {
						ChatWinText += $"Время вышло:\n\nЖивые:\n{impP}\nМертвые:\n{crwP}"; }
					else {
						if (teamwin) ChatWinText += $"Итоги Хитмана:\n\nПобедитель:\n{impP}\nПроигравшие:\n{crwP}"; }
					break;
			}
		}
		
		public static string HueToHex(byte hue)
		{
			double h = hue / 255.0 * 360.0;

			double s = 1.0;
			double v = 1.0;

			double c = v * s;
			double x = c * (1 - Math.Abs((h / 60.0) % 2 - 1));
			double m = v - c;

			double r = 0, g = 0, b = 0;

			if (h < 60)       { r = c; g = x; }
			else if (h < 120) { r = x; g = c; }
			else if (h < 180) { g = c; b = x; }
			else if (h < 240) { g = x; b = c; }
			else if (h < 300) { r = x; b = c; }
			else              { r = c; b = x; }

			byte R = (byte)((r + m) * 255);
			byte G = (byte)((g + m) * 255);
			byte B = (byte)((b + m) * 255);

			return $"{R:X2}{G:X2}{B:X2}";
		}
		
		[HarmonyPatch(typeof(EjectMainMenu), nameof(EjectMainMenu.EjectCrewmate))]
		public static class EjectMainMenuEjectCrewmatePatch
		{
			public static bool Prefix(EjectMainMenu __instance)
			{
				for (int i = 0; i < 50; i++)
				{
					PlayerParticle playerParticle = __instance.pool.Get<PlayerParticle>();
					PlayerMaterial.SetColors(UnityEngine.Random.Range(0, 17), playerParticle.myRend);
					__instance.PlacePlayer(playerParticle, false);
				}
				return false;
			}
		}
		
        [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.Update))]
        public static class UpdatePatch
        {
			private static bool touchTriggered = false;
            public static void Postfix()
            {
				if (!Enum.TryParse(knopkaDlyaOtkritiyaMenuMMPuL.Value, true, out KeyCode keyCode)) keyCode = KeyCode.F3;
				if (!Enum.TryParse(knopkaDlyaOtpravkiPravil.Value, true, out KeyCode keyCode1)) keyCode1 = KeyCode.F1;
				if (!Enum.TryParse(knopkaDlyaOtpravkiNastroek.Value, true, out KeyCode keyCode2)) keyCode2 = KeyCode.F2;
				if (Input.GetKeyDown(keyCode)) ShowMenu = !ShowMenu;
				var host = AmongUsClient.Instance.GetHost();
				if (Input.GetKeyDown(keyCode1) && Time.time >= nextSendTime && host != null && playerVersions.ContainsKey(host.Character?.PlayerId ?? byte.MaxValue))
				{
					nextSendTime = Time.time + 10f;
					SendGMRules();
				}
				if (Input.GetKeyDown(keyCode2) && Time.time >= nextSendTime && AmongUsClient.Instance.AmHost)
				{
					nextSendTime = Time.time + 10f;
					SendGMSettings();
				}
				
				if (Input.touchCount == 3 && !touchTriggered) {
					ShowMenu = !ShowMenu;
					touchTriggered = true; }
				if (Input.touchCount < 3) touchTriggered = false; 
				
				if (MultiModePlugin.NeedToSnapHost)
				{
					// Накапливаем время между кадрами
					MultiModePlugin.HostSnapTimer += Time.deltaTime;

					// Как только прошло 0.15 секунды (хватает, чтобы игра завершила рывок к трупу)
					if (MultiModePlugin.HostSnapTimer >= 0.15f)
					{
						if (PlayerControl.LocalPlayer != null)
						{
							// Возвращаем хоста обратно на исходную позицию
							PlayerControl.LocalPlayer.NetTransform.RpcSnapTo(MultiModePlugin.HostTargetSnapPosition);
							UnityEngine.Debug.Log($"[HotPotato Timer] Хост возвращен на позицию: {MultiModePlugin.HostTargetSnapPosition}");
						}
						
						// Выключаем триггер
						MultiModePlugin.NeedToSnapHost = false;
						MultiModePlugin.HostSnapTimer = 0f;
					}
				}
				

                if (AmongUsClient.Instance.AmHost && GameData.Instance != null)
                {
                    bool isGameStarted = AmongUsClient.Instance.GameState == AmongUsClient.GameStates.Started;

                    if (isGameStarted)
					{
						if (GameModeTab == 3)
						{
							UpdateZombieMode();
						}
						else if (GameModeTab == 2)
						{
							UpdateMiniGamesMode(); // Вызываем новый метод с задержкой
						}
						else if (GameModeTab == 4)
						{
							UpdateHotPotatoMode(); // Вызываем логику картошки
						}
						else if (GameModeTab == 5)
						{
							UpdateFreezeTagMode(); // 
						}
						else if (GameModeTab == 6)
						{
							UpdateTrafficLightMode(); // Логика светофора
						}
						else if (GameModeTab == 8)
						{
							UpdateCopsAndRobbersMode();
						}
					}
					else
					{
						savedTasks = null;
						IsSSPartySwapActive = false;
						IsSSPartyActive = false;
						IsChaosActive = false;
						// Сброс всех состояний при выходе в лобби
						_zombieGameActive = false;
						_patientZeroSpawned = false;
						_zombieTimer = 0f;
						_zombieMatchTimer = 0f;
						
						_miniGamesApplied = false;
						_miniGamesTimer = 0f;
						MiniGameCloneActive = false;
						MiniGameCloneFails.Clear();
						MiniGameSchoolActive = false;
						MiniGameSchoolFails.Clear();
						
						// Сброс Hot Potato
						_potatoGameActive = false;
						_firstPotatoSpawned = false;
						_potatoGlobalTimer = 0f;
						_potatoSpawnTimer = 0f;
						_potatoDetonationTimer = 0f;
						_potatoCooldownTimer = 0f;
						_playerWithPotatoId = 255;
						
						// Сброс Freeze Tag состояний
						_freezeTagGameActive = false; // <- ДОБАВИТЬ СТРОКУ
						_freezeTagGlobalTimer = 0f;  // <- ДОБАВИТЬ СТРОКУ
						_freezeTagStarted = false;    // <- ДОБАВИТЬ СТРОКУ
						FrozenTimers.Clear();         // <- ДОБАВИТЬ СТРОКУ
						PlayerCooldowns.Clear();      // <- ДОБАВИТЬ СТРОКУ
						TaggerIds.Clear();            // <- ДОБАВИТЬ СТРОКУ
						
						_trafficGameActive = false;
						_trafficStateTimer = 0f;
						_trafficRedGraceTimer = 0f;
						_trafficGraceActive = false;
						_trafficGlobalTimer = 0f;
						TrafficRedPositions.Clear();
						TrafficCompletedPlayers.Clear();
						
						IsFFAActive = false;
						
						_copsGameActive = false;
						_copsTeleported = false;
						_copsReady = false;
						_copsGlobalTimer = 0f;
						IsInJail.Clear();
						_copCatchCooldowns.Clear();
						
						RoomRushActive = false;
						
						hitmanGameActive = false;
						hitmanTargets.Clear();
						
						TrackedColors.Clear();
					}
                }
				

				if (MultiModePlugin.NeedToResetLobby && ShipStatus.Instance == null) MultiModePlugin.ResetTimer += Time.deltaTime;

				// Ждем ровно 3 секунды, пока всё окончательно прогрузится
				if (MultiModePlugin.ResetTimer >= 3.0f)
				{
					MultiModePlugin.NeedToResetLobby = false; // Выключаем триггер, чтобы сброс сработал ТОЛЬКО ОДИН РАЗ
					MultiModePlugin.ResetTimer = 0f;
					
					// Наш старый добрый метод сброса из бэкапа
					if (endfromgame)
					{
						endfromgame = false;
						CustomNetworkHelper.ResetAllPlayersToLobbySettings();
						
						if (ChatWinText != "" && !disabledChatWinText) SendChatText(ChatWinText, false);
						ChatWinText = "";
					}
				}
            }
        }
		
		[HarmonyPatch(typeof(PlayerPhysics), nameof(PlayerPhysics.LateUpdate))]
		public static class LateUpdatePatch
		{
			public static void Postfix(PlayerPhysics __instance)
			{
				if (!AmongUsClient.Instance.IsGameStarted)
				{
					if (playerVersions.TryGetValue(__instance.myPlayer.PlayerId, out uint v))
					{
						var (hue, major, minor, patch) = UnpackVersion(v);
						if (major == mmpulverX && minor == mmpulverY && patch == mmpulverZ) __instance.myPlayer.cosmetics.SetName($"<size=70%><color=#{HueToHex(hue)}>MMPuL {major}.{minor}.{patch}</color></size>\n{__instance.myPlayer.Data.PlayerName}");
						else __instance.myPlayer.cosmetics.SetName($"<size=70%>*<color=#{HueToHex(hue)}>MMPuL {major}.{minor}.{patch}</color></size>\n{__instance.myPlayer.Data.PlayerName}");
						__instance.myPlayer.cosmetics.nameText.transform.localPosition = new Vector3(0f, 0.093f, 0f);
					}
				}
			}
		}
		
		[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameEnd))]
		public static class OnGameEndPatch
		{
			public static void Postfix()
			{
				endfromgame = true;
			}
		}
		[HarmonyPatch(typeof(GameManager), nameof(GameManager.RpcEndGame))]
		public static class GameManagerRpcEndGamePatch
		{
			public static void Prefix(GameOverReason endReason)
			{
				if (GameModeTab == 1 || GameModeTab == 2)
				{
					bool w = true; bool d = false;
					if (GameManager.Instance.DidHumansWin(endReason)) w = false;
					if (endReason == GameOverReason.ImpostorDisconnect) d = true;
					// Добавляем счётчик убийств к каждому предателю
					string impsWithKills = "";
					foreach (var kv in ClassicImpLines)
						impsWithKills += $"\t{kv.Value}{KillsSuffix(kv.Key)}\n";
					if (impsWithKills == "") impsWithKills = ImpsStr;
					BuildChatWinText(impsWithKills, CrewStr, GM.Classic, w, d);
				}
			}
		}
		[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnDisconnected))]
		public static class OnDisconnectedPatch
		{
			public static void Postfix()
			{
				endfromgame = false;
			}
		}
		[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameJoined))]
		public static class OnGameJoinedPatch
		{
			public static void Postfix(AmongUsClient __instance)
			{
				playerVersions.Clear();
				
				Coroutines.Instance.RpcVersion();
			}
		}
		[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnPlayerLeft))]
		public static class OnPlayerLeftPatch
		{
			public static void Postfix(AmongUsClient __instance, [HarmonyArgument(0)] ClientData data, [HarmonyArgument(1)] DisconnectReasons reason)
			{
				playerVersions.Remove(data?.Character?.PlayerId ?? byte.MaxValue);
				
				if (GameModeTab == 10 && hitmanGameActive && data.Character != null && AmongUsClient.Instance.AmHost)
				{
					HitmanRemovePlayer(data.Character.PlayerId);
				}
			}
		}
		[HarmonyPatch(typeof(NetworkedPlayerInfo), nameof(NetworkedPlayerInfo.RpcSetTasks))]
		public static class RpcSetTasksPatch
		{
			private static bool ShouldUseSameTasks() {return SameTasks && (GameModeTab == 2 || GameModeTab == 6 || GameModeTab == 8);}
			
			public static void Prefix(NetworkedPlayerInfo __instance, ref Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<byte> taskTypeIds)
			{
				if (__instance == null || !ShouldUseSameTasks())
					return;

				// Если задания первого игрока уже сохранены,
				// подменяем массив для следующего игрока.
				byte[] saved = savedTasks;

				if (saved != null)
				{
					taskTypeIds = new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<byte>(saved.Length);

					for (int i = 0; i < saved.Length; i++)
						taskTypeIds[i] = saved[i];
				}
			}
			
			public static void Postfix(NetworkedPlayerInfo __instance, Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<byte> taskTypeIds)
			{
				if (__instance == null) return;
				
				if (ShouldUseSameTasks())
				{
					// Сохраняем задания первого игрока.
					if (savedTasks == null &&
						taskTypeIds != null &&
						taskTypeIds.Length > 0)
					{
						byte[] tasks = new byte[taskTypeIds.Length];

						for (int i = 0; i < taskTypeIds.Length; i++)
							tasks[i] = taskTypeIds[i];

						savedTasks = (byte[])tasks.Clone();
					}
				}
				
				if (taskTypeIds == null || taskTypeIds.Length == 0) return;
				if (GameModeTab == 3 || GameModeTab == 4 || GameModeTab == 5)
				{
					Coroutines.Instance.CoClearTaskStart(__instance);
				}
			}
		}
		[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.MurderPlayer))]
		public static class MurderPlayerPatch
		{
			public static void Postfix(PlayerControl __instance, PlayerControl target, MurderResultFlags resultFlags)
			{
				// Счётчик убийств для Классики, Мини-игр, ФФА и Хитмана
				if ((GameModeTab == 1 || GameModeTab == 2 || GameModeTab == 7 || GameModeTab == 10)
					&& __instance != null && target != null && (resultFlags & MurderResultFlags.Succeeded) != 0)
				{
					KillCounts.TryGetValue(__instance.PlayerId, out int kc);
					KillCounts[__instance.PlayerId] = kc + 1;
				}
				if (GameModeTab == 2)
				{
					if (MiniGameCloneActive)
					{
						if (__instance.shapeshiftTargetPlayerId != target.PlayerId)
						{
							if (!MiniGameCloneFails.ContainsKey(__instance.PlayerId)) MiniGameCloneFails[__instance.PlayerId] = 0;
							MiniGameCloneFails[__instance.PlayerId]++;
							UnityEngine.Debug.Log($"[MMPuL] {__instance.Data.PlayerName} убил игрока в которого не был заморфлен.");
							if (MiniGameCloneFails[__instance.PlayerId] > MiniGameCloneMaxFails)
							{
								__instance.RpcSetRole(RoleTypes.ImpostorGhost, true);
								UnityEngine.Debug.Log($"[MMPuL] {__instance.Data.PlayerName} превращаен в призрака.");
							}
						}
					}
					if (MiniGameSchoolActive)
					{
						bool isinroom = IsPlayerInRoom(target);
						if (target == PlayerControl.LocalPlayer) isinroom = HostRoom1SAgo();
						
						if (isinroom)
						{
							if (!MiniGameSchoolFails.ContainsKey(__instance.PlayerId)) MiniGameSchoolFails[__instance.PlayerId] = 0;
							MiniGameSchoolFails[__instance.PlayerId]++;
							UnityEngine.Debug.Log($"[MMPuL] {__instance.Data.PlayerName} убил игрока в комнате.");
							if (MiniGameSchoolFails[__instance.PlayerId] > MiniGameSchoolMaxFails)
							{
								__instance.RpcSetRole(RoleTypes.ImpostorGhost, true);
								UnityEngine.Debug.Log($"[MMPuL] {__instance.Data.PlayerName} превращаен в призрака.");
							}
						}
					}
				}
				if (GameModeTab == 10 && hitmanGameActive && AmongUsClient.Instance.AmHost && target != null && (resultFlags & MurderResultFlags.Succeeded) != 0)
				{
					if (!hitmanTargets.TryGetValue(__instance.PlayerId, out byte currentTarget)) return;
					if (target.PlayerId == currentTarget)
				{
						// Верная цель: охотник забирает цель жертвы
						HitmanRemovePlayer(target.PlayerId);
					}
					else
					{
						// Убит не тот: жертва выбывает, а убийца умирает
						HitmanRemovePlayer(target.PlayerId);
						__instance.RpcSetRole(RoleTypes.CrewmateGhost, true);
						HitmanRemovePlayer(__instance.PlayerId);
					}
				}
			}
		}
		[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.RpcMurderPlayer))]
		public static class RpcMurderPlayerPatch
		{
			public static bool Prefix(PlayerControl __instance, PlayerControl target, bool didSucceed)
			{
				if (_zombieGameActive) return false;
				return true;
			}
		}
		[HarmonyPatch(typeof(IGameOptionsExtensions), nameof(IGameOptionsExtensions.GetAdjustedNumImpostors))]
		public static class GetAdjustedNumImpostorsPatch
		{
			public static void Postfix(ref int __result)
			{
				if (GameModeTab == 1 && MoreImpsMode)
					__result = impcount;
			}
		}
		[HarmonyPatch(typeof(RoleManager), nameof(RoleManager.SelectRoles))]
        public static class RoleManagerSelectRolesPatch
        {
            public static bool Prefix()
            {
				KillCounts.Clear();
				ClassicImpLines.Clear();
				if (GameModeTab == 4 || GameModeTab == 5 || GameModeTab == 6 || GameModeTab == 8 || GameModeTab == 9)
				{
					foreach (PlayerControl p in PlayerControl.AllPlayerControls)
					{
						p.RpcSetRole(RoleTypes.Crewmate, false);
					}
					return false;
				}
				if (GameModeTab == 7)
				{
					IsFFAActive = true;
					IsTeamFFAActive = teamFFA;
					Coroutines.Instance.CoFFAModeStart();
					return false;
				}
				if (GameModeTab == 3)
				{
					var zombieImp = PlayerControl.AllPlayerControls[UnityEngine.Random.Range(0, PlayerControl.AllPlayerControls.Count)];
					_savedImpostorId = (sbyte)zombieImp.PlayerId;
					BatchedMessage batch = new BatchedMessage(zombieImp.Data.ClientId);
					batch.QueueSetRole(zombieImp, RoleTypes.Impostor, false);
					batch.FinishBatch();
					foreach (PlayerControl p in PlayerControl.AllPlayerControls)
					{
						p.RpcSetRole(RoleTypes.Crewmate, false);
					}
					return false;
				}
				if (GameModeTab == 10)
				{
					hitmanTargets.Clear();
					hitmanGameActive = true;
					IsTeamFFAActive = false;
					Coroutines.Instance.CoFFAModeStart();
					BatchedMessage batch = new BatchedMessage();
					foreach (PlayerControl p in PlayerControl.AllPlayerControls)
					{
						batch.QueueSetColor(p, 10);
					}
					batch.FinishBatch();
					List<byte> players = PlayerControl.AllPlayerControls.ToArray().Select(p => p.PlayerId).ToList();
					players = players.OrderBy(x => UnityEngine.Random.value).ToList();
					for (int i = 0; i < players.Count; i++)
					{
						hitmanTargets[players[i]] = players[(i + 1) % players.Count];
						var newRed = GameData.Instance.GetPlayerById(players[(i + 1) % players.Count]);
						var Hunter = GameData.Instance.GetPlayerById(players[i]);
						if (newRed != null && Hunter != null) {
							BatchedMessage batch1 = new BatchedMessage(Hunter.ClientId);
							batch1.QueueSetColor(newRed.Object, 0);
							batch1.FinishBatch();
						}
					}
					return false;
				}
				return true;
			}
			
			public static void Postfix()
			{
				ImpsStr = "";
				CrewStr = "";
				ClassicImpLines.Clear();
				foreach (var p in PlayerControl.AllPlayerControls)
				{
					string strRole = p.Data.Role.Role switch
					{
						RoleTypes.Crewmate => "Мирн",
						RoleTypes.Impostor => "Пред",
						RoleTypes.Scientist => "Уч",
						RoleTypes.Engineer => "Инж",
						RoleTypes.GuardianAngel => "Ангел",
						RoleTypes.Shapeshifter => "Морф",
						RoleTypes.CrewmateGhost => "Гост",
						RoleTypes.ImpostorGhost => "Гост",
						RoleTypes.Noisemaker => "Паник",
						RoleTypes.Phantom => "Фант",
						RoleTypes.Tracker => "След",
						RoleTypes.Detective => "Дек",
						RoleTypes.Viper => "Гадюк",
						RoleTypes.Judge => "Судья",
						RoleTypes.SpiritGuide => "Инф",
						_ => "?"
					};
					if (p.Data.Role.IsImpostor)
					{
						ImpsStr += $"\t{p.Data.PlayerName} ({strRole})\n";
						ClassicImpLines.Add(new KeyValuePair<byte, string>(p.PlayerId, $"{p.Data.PlayerName} ({strRole})"));
					}
					else
						CrewStr += $"\t{p.Data.PlayerName} ({strRole})\n";
				}
			}
		}
		
		[HarmonyPatch(typeof(LobbyBehaviour), nameof(LobbyBehaviour.Start))]
		public static class LobbyStartResetPatch
		{
			[HarmonyPostfix]
			public static void Postfix()
			{
				// Проверяем, что мы хост комнаты, так как только хост имеет право раздавать настройки
				if (AmongUsClient.Instance != null && AmongUsClient.Instance.AmHost)
				{
					MultiModePlugin.NeedToResetLobby = true;
					MultiModePlugin.ResetTimer = 0f;
					nextSendTime = 15f;
				}
			}
		}
        // Ловим старт раунда для первичной выдачи цветов
        [HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.Start))]
		public static class GameStartPatch
		{
			public static void Postfix()
			{
				if (!AmongUsClient.Instance.AmHost || GameData.Instance == null) return;
				Coroutines.Instance.RecordPositionsRoutineStart(PlayerControl.LocalPlayer);
				// Как только карта загрузилась и игра началась, намертво клонируем настройки лобби в бэкап
				if (GameManager.Instance != null && GameManager.Instance.LogicOptions != null)
				{
					MultiModePlugin.SavedLobbyOptionsBackup = CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
				}

				TrackedColors.Clear(); // Очищаем кэш
				if (GameModeTab == 1)
				{
					if (ChaosMode) {IsChaosActive = true; Coroutines.Instance.CoChaosModeStart();}
					if (SSPartyMode) 
					{
						if (!SSPartySwapMode)
						{
							IsSSPartyActive = true;
							if (selectedPlayer == 0)
							{
								var players = PlayerControl.AllPlayerControls;
								TargetPlayer = players[UnityEngine.Random.Range(0, players.Count)];
							}
							else
							{
								TargetPlayer = PlayerControl.AllPlayerControls[selectedPlayer - 1];
							}
							Coroutines.Instance.CoSSPartyStart(TargetPlayer);
						}
						else
						{
							IsSSPartySwapActive = true;
							Coroutines.Instance.CoSSPartySwapStart();
						}
					}
				}
				else if (GameModeTab == 2)
				{
					_miniGamesTimer = 0f;
					_miniGamesApplied = false; // Разрешаем запуск таймера мини-игры
					if (MiniGameClone) MiniGameCloneActive = true;
					if (MiniGameSchool) MiniGameSchoolActive = true;
				}
				else if (GameModeTab == 3)
				{
					// Для зомби оставляем как есть — красим всех в голубой (10) на старте
					foreach (var p in GameData.Instance.AllPlayers)
					{
						if (p != null && p.Object != null) SetPlayerColorSecure(p.Object, 10);
					}
					_zombieTimer = 0f;
					_patientZeroSpawned = false;
					_zombieGameActive = true;
				}
				else if (GameModeTab == 4)
				{
					// На старте все игроки получают голубой цвет
					foreach (var p in GameData.Instance.AllPlayers)
					{
						if (p != null && p.Object != null) SetPlayerColorSecure(p.Object, 10);
					}
					_potatoGameActive = true;
					_firstPotatoSpawned = false;
					_potatoGlobalTimer = 0f;
					_potatoSpawnTimer = 0f;
					_playerWithPotatoId = 255;
				}
				else if (GameModeTab == 5) // <- ДОБАВИТЬ ВЕСЬ ЭТОТ БЛОК СЮДА
				{
					// Изначально красим всех в лаймовый (11), пока идет отсчет до выбора салок
					foreach (var p in GameData.Instance.AllPlayers)
					{
						if (p != null && p.Object != null) SetPlayerColorSecure(p.Object, 11);
					}
					
					_freezeTagGameActive = true;
					_freezeTagGlobalTimer = 0f;
					_freezeTagStarted = false;
					FrozenTimers.Clear();
					PlayerCooldowns.Clear();
					TaggerIds.Clear();
				}
				else if (GameModeTab == 6)
				{
					// На старте перекрашиваем всех игроков в Лаймовый (Зеленый свет)
					foreach (var p in GameData.Instance.AllPlayers)
					{
						if (p != null && p.Object != null) SetPlayerColorSecure(p.Object, 11);
					}
					_trafficGameActive = true;
					CurrentTrafficState = TrafficState.Green;
					_trafficStateTimer = 0f;
					_trafficGraceActive = false;
					TrafficRedPositions.Clear();
					TrafficCompletedPlayers.Clear();
				}
				else if (GameModeTab == 8)
				{
					// Очищаем тюрьму
					IsInJail.Clear();
					_copCatchCooldowns.Clear();
					_copsGlobalTimer = 0f;
					_copsGameActive = true;
					_copsTeleported = false;
					_copsReady = false;
					var players = PlayerControl.AllPlayerControls;

					System.Random random = new();

					for (int i = players.Count - 1; i > 0; i--)
					{
						int j = random.Next(i + 1);
						(players[i], players[j]) = (players[j], players[i]);
					}

					int copsCount = Math.Min(CopsCount, players.Count);

					for (int i = 0; i < players.Count; i++)
					{
						if (i < copsCount)
						{
							SetPlayerColorSecure(players[i], 1);
						}
						else
						{
							IsInJail[players[i].PlayerId] = false;
							SetPlayerColorSecure(players[i], 6);
						}
					}
				}
				else if (GameModeTab == 9)
				{
					Coroutines.Instance.CoRoomRushStart();
				}
				else if (GameModeTab == 10)
				{
					hitmanGameActive = true;
					hitmanMatchId++;
					Coroutines.Instance.CoHitmanStart();
					/* IGameOptions privateOptions = MultiModePlugin.CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
					privateOptions.SetFloat(FloatOptionNames.ProtectionDurationSeconds, 2.99f);
					privateOptions.SetBool(BoolOptionNames.ImpostorsCanSeeProtect, true);
					if (privateOptions.GetFloat(FloatOptionNames.KillCooldown) <= 6.5f) privateOptions.SetFloat(FloatOptionNames.KillCooldown, 6.5f);
					MultiModePlugin.CustomNetworkHelper.SendPrivateOptions(privateOptions, PlayerControl.LocalPlayer.OwnerId); */
				}
			}
		}

		[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.HandleRpc))]
		public static class PlayerControlHandleRpcPatch
		{
			public static void Postfix(PlayerControl __instance, [HarmonyArgument(0)] byte callId, [HarmonyArgument(1)] MessageReader reader)
			{
				switch (callId)
				{
					case 111:
						uint version = reader.ReadUInt32();
						if (playerVersions.TryAdd(__instance.PlayerId, version))
						{
							Coroutines.Instance.RpcVersion();
							if (AmongUsClient.Instance.AmHost) Coroutines.Instance.RpcGM();
						}
						break;
					case 112:
						byte gm = reader.ReadByte();
						if (__instance.Data.ClientId == AmongUsClient.Instance.HostId) GameModeTab = gm;
						break;
				}
			}
		}

        // Логика зомби-режима
		private static void UpdateZombieMode()
		{
			if (!_zombieGameActive || !GameManager.Instance || !GameManager.Instance.GameHasStarted) return;
			
			// 1. Проверка на выход сохраненного преда в любой момент игры
			if (_savedImpostorId != -1 && !_patientZeroSpawned)
			{
				var savedPlayer = GameData.Instance.GetPlayerById((byte)_savedImpostorId);
				// Если игрок отсутствует, отключился (Disconnected) или его объект уничтожен
				if (savedPlayer == null || savedPlayer.Disconnected || savedPlayer.Object == null)
				{
					_zombieGameActive = false;
					UnityEngine.Debug.Log("[MMPuL] Нулевой пациент вышел из игры.");
					Coroutines.Instance.CoEndGameStart(false, GM.Zombie, 3f, true);
					return;
				}
			}
			
			if (!_patientZeroSpawned)
			{
				_zombieTimer += Time.deltaTime;
				byte mapId = GameManager.Instance.LogicOptions.MapId;
				bool SpawnImmediately = ZombieSpawnImmediately && mapId != 4;
				// 2. АКТИВАЦИЯ ЗОМБИ: Через 25 секунд превращаем его в Нулевого Пациента
				if (_zombieTimer >= 25f || SpawnImmediately)
				{
					// Если мы успешно запомнили импостора на старте
					if (_savedImpostorId != -1)
					{
						var p = GameData.Instance.GetPlayerById((byte)_savedImpostorId);
						if (p != null && p.Object != null)
						{
							if (ZombieSpawnImmediately) {
								switch (mapId)
								{
									case 0:
									case 3: p.Object.MyPhysics.RpcBootFromVent(9); break;
									case 1: p.Object.MyPhysics.RpcBootFromVent(3); break;
									case 2: p.Object.MyPhysics.RpcBootFromVent(5); break;
									case 5: p.Object.MyPhysics.RpcBootFromVent(2); break;
								}
							}
							SetPlayerColorSecure(p.Object, 2); // Нулевой пациент стал зеленым зомби
							_patientZeroSpawned = true;
							UnityEngine.Debug.Log($"[MMPuL] {p.PlayerName} стал Нулевым Пациентом.");
						}
					}
					else
					{
						// Резервный вариант: если на старте не успели поймать, ищем любого живого (хотя первый if должен отработать)
						foreach (var p in GameData.Instance.AllPlayers)
						{
							if (p != null && p.Object != null && !p.IsDead)
							{
								p.Object.RpcSetRole(RoleTypes.Crewmate, true);
								SetPlayerColorSecure(p.Object, 2);
								_patientZeroSpawned = true;
								break;
							}
						}
					}
				}
			}
			
			// 2. Проверка дистанций касания (только после того, как зомби появился)
			if (!_patientZeroSpawned) return; // Пока таймер не вышел, никто никого не заражает
			
			// Дополнительная проверка: если нулевой пациент появился, 
			// считаем количество живых зомби (цвет == 2)
			int livingZombiesCount = 0;
			foreach (var p in GameData.Instance.AllPlayers)
			{
				if (p != null && p.Object != null && !p.IsDead && !p.Disconnected)
				{
					if (GetPlayerColor(p.Object) == 2)
					{
						livingZombiesCount++;
					}
				}
			}

			// Если зомби 0
			if (livingZombiesCount == 0)
			{
				_zombieGameActive = false;
				UnityEngine.Debug.Log("[MMPuL] Все зомби вышли из игры.");
				Coroutines.Instance.CoEndGameStart(false, GM.Zombie, 3f, true);
				return;
			}
			// Отсчет времени идет только после спавна зомби
			_zombieMatchTimer += Time.deltaTime;

			if (_zombieMatchTimer >= ZombieMatchDuration)
			{
				_zombieGameActive = false;
				UnityEngine.Debug.Log("[MMPuL] Зомби проиграли по времени");
				Coroutines.Instance.CoEndGameStart(false, GM.Zombie);
				return;
			}

			// 3. Проверка дистанций касания (с учетом вентиляций, лестниц и платформ)
			var players = GameData.Instance.AllPlayers;
			bool humansLeft = false;

			for (int i = 0; i < players.Count; i++)
			{
				var p1 = players[i];
				if (p1 == null || p1.Object == null || p1.IsDead) continue;

				int p1Color = GetPlayerColor(p1.Object);
				if (p1Color == 10) humansLeft = true; // Нашли выжившего человека (Голубой)

				for (int j = i + 1; j < players.Count; j++)
				{
					var p2 = players[j];
					if (p2 == null || p2.Object == null || p2.IsDead) continue;

					int p2Color = GetPlayerColor(p2.Object);

					// Проверяем контакт «Зомби (2) <-> Человек (10)»
					if ((p1Color == 2 && p2Color == 10) || (p1Color == 10 && p2Color == 2))
					{
						if (IsInRange(p1.Object, p2.Object, InfectionDistance))
						{
							// Заражаем! Кто был голубым (10), становится зеленым (2)
							if (p1Color == 10) SetPlayerColorSecure(p1.Object, 2);
							if (p2Color == 10) SetPlayerColorSecure(p2.Object, 2);
						}
					}
				}
			}

			// 3. Конец игры (если людей больше нет)
			if (!humansLeft && players.Count > 1)
			{
				_zombieGameActive = false;
				UnityEngine.Debug.Log("[MMPuL] Зомби всех заразили");
				Coroutines.Instance.CoEndGameStart(true, GM.Zombie);
				return;
			}
		}
		private static void UpdateMiniGamesMode()
		{
			if (_miniGamesApplied) return; // Если уже покрасили, ничего не делаем

			_miniGamesTimer += Time.deltaTime;
			if (_miniGamesTimer >= 8f) // Ждем ровно 2 секунды после старта карты
			{
				foreach (var p in GameData.Instance.AllPlayers)
				{
					if (p == null || p.Object == null) continue;

					// Теперь p.Role.IsImpostor сработает на 100%, так как пакеты уже пришли
					bool isImpostor = p.Role != null && p.Role.IsImpostor;
					byte colorId = isImpostor ? (byte)0 : (byte)10; // 0 - Красный, 10 - Голубой
					
					SetPlayerColorSecure(p.Object, colorId);
				}
				_miniGamesApplied = true; // Отключаем таймер, красим один раз за раунд
			}
		}
		private static void UpdateHotPotatoMode()
		{
			if (!_potatoGameActive) return;

			// 1. Таймер глобальной длительности игры
			_potatoGlobalTimer += Time.deltaTime;
			if (_potatoGlobalTimer >= PotatoMatchDuration)
			{
				_potatoGameActive = false;
				UnityEngine.Debug.Log("[MMPuL] Время вышло! Выжившие победили!");
				Coroutines.Instance.CoEndGameStart(true, GM.HotPotato);
				return;
			}

			// Ограничение кулдауна передачи между игроками
			if (_potatoCooldownTimer > 0f) _potatoCooldownTimer -= Time.deltaTime;

			// 2. Ожидание 10 секунд и спавн первой картошки
			if (!_firstPotatoSpawned)
			{
				_potatoSpawnTimer += Time.deltaTime;
				if (_potatoSpawnTimer >= 10f)
				{
					// Выбираем случайного живого игрока
					List<PlayerControl> alivePlayers = new List<PlayerControl>();
					foreach (var p in GameData.Instance.AllPlayers)
					{
						if (p != null && !p.IsDead && p.Object != null) alivePlayers.Add(p.Object);
					}

					if (alivePlayers.Count > 0)
					{
						int index = UnityEngine.Random.Range(0, alivePlayers.Count);
						PlayerControl target = alivePlayers[index];

						_playerWithPotatoId = target.PlayerId;
						_firstPotatoSpawned = true;
						_potatoDetonationTimer = 0f;
						_potatoBlackWarningTriggered = false; // <-- НОВОЕ: сбрасываем флаг при спавне

						SetPlayerColorSecure(target, 4); // Выдаем картошку — Оранжевый (4)
						UnityEngine.Debug.Log($"[MMPuL] Первая картошка выдана: {target.Data.PlayerName}");
					}
				}
				return; 
			}

			// 3. Логика удержания карточки и взрыва
			var currentPotatoPlayer = GameData.Instance.GetPlayerById(_playerWithPotatoId)?.Object;
			
			// --- ЗАЩИТА ОТ ВЫЛЕТА ИГРОКА С КАРТОШКОЙ ---
			if (currentPotatoPlayer == null || currentPotatoPlayer.Data == null || currentPotatoPlayer.Data.Disconnected)
			{
				UnityEngine.Debug.Log("[MMPuL] Игрок с картошкой вышел из игры! Ищем нового ведущего...");
				
				List<PlayerControl> remainingPlayers = new List<PlayerControl>();
				foreach (var p in GameData.Instance.AllPlayers)
				{
					if (p != null && !p.IsDead && p.Object != null && !p.Disconnected && p.PlayerId != _playerWithPotatoId) 
						remainingPlayers.Add(p.Object);
				}

				if (remainingPlayers.Count > 1)
				{
					int nextIndex = UnityEngine.Random.Range(0, remainingPlayers.Count);
					PlayerControl nextTarget = remainingPlayers[nextIndex];

					_playerWithPotatoId = nextTarget.PlayerId;
					_potatoDetonationTimer = 0f; 
					_potatoCooldownTimer = PotatoTransferCooldown; 
					_potatoBlackWarningTriggered = false; // <-- НОВОЕ: сбрасываем флаг

					SetPlayerColorSecure(nextTarget, 4); // Красим в оранжевый
					UnityEngine.Debug.Log($"[MMPuL] Новая картошка выдана игроку: {nextTarget.Data.PlayerName} взамен вылетевшего.");
				}
				else
				{
					_potatoGameActive = false;
					Coroutines.Instance.CoEndGameStart(true, GM.HotPotato);
				}
				return; 
			}
			
			if (currentPotatoPlayer != null && !currentPotatoPlayer.Data.IsDead)
			{
				_potatoDetonationTimer += Time.deltaTime;

				// --- НОВОЕ: Проверка на последние 3 секунды до взрыва ---
				float timeRemaining = PotatoDetonationTime - _potatoDetonationTimer;
				if (timeRemaining <= 3.0f && !_potatoBlackWarningTriggered)
				{
					_potatoBlackWarningTriggered = true;
					SetPlayerColorSecure(currentPotatoPlayer, 6); // Меняем на чёрный (id 6)
					UnityEngine.Debug.Log($"[MMPuL] Внимание! До взрыва 3 секунды, игрок {currentPotatoPlayer.Data.PlayerName} стал черным!");
				}
				// --------------------------------------------------------

				// Взрыв игрока по истечении времени
				if (_potatoDetonationTimer >= PotatoDetonationTime)
				{
					UnityEngine.Debug.Log($"[MMPuL] Игрок {currentPotatoPlayer.Data.PlayerName} взорвался!");

					currentPotatoPlayer.RpcSetRole(RoleTypes.CrewmateGhost, true);
					
					List<PlayerControl> remainingPlayers = new List<PlayerControl>();
					foreach (var p in GameData.Instance.AllPlayers)
					{
						if (p != null && !p.IsDead && p.Object != null && p.PlayerId != _playerWithPotatoId) 
							remainingPlayers.Add(p.Object);
					}

					if (remainingPlayers.Count > 1)
					{
						int nextIndex = UnityEngine.Random.Range(0, remainingPlayers.Count);
						PlayerControl nextTarget = remainingPlayers[nextIndex];

						_playerWithPotatoId = nextTarget.PlayerId;
						_potatoDetonationTimer = 0f;
						_potatoCooldownTimer = PotatoTransferCooldown;
						_potatoBlackWarningTriggered = false; // <-- НОВОЕ: сбрасываем флаг для следующего игрока

						SetPlayerColorSecure(nextTarget, 4);
					}
					else
					{
						_potatoGameActive = false;
						Coroutines.Instance.CoEndGameStart(true, GM.HotPotato);
					}
					return;
				}

				// 4. Передача картошки при касании (Оранжевый/Чёрный -> Голубой)
				if (_potatoCooldownTimer <= 0f)
				{
					foreach (var p in GameData.Instance.AllPlayers)
					{
						if (p == null || p.IsDead || p.Object == null || p.PlayerId == _playerWithPotatoId) continue;
						
						if (IsInRange(currentPotatoPlayer, p.Object, PotatoTransferDistance))
						{
							PlayerControl oldPotatoOwner = currentPotatoPlayer;
							PlayerControl newPotatoOwner = p.Object;

							_playerWithPotatoId = newPotatoOwner.PlayerId;
							_potatoCooldownTimer = PotatoTransferCooldown; 
							
							_potatoBlackWarningTriggered = false; // <-- НОВОЕ: сбрасываем флаг при передаче, чтобы у нового игрока таймер шёл заново

							SetPlayerColorSecure(oldPotatoOwner, 10); // Старый становится голубым
							SetPlayerColorSecure(newPotatoOwner, 4);  // Новый становится оранжевым

							UnityEngine.Debug.Log($"[MMPuL] Картошка передана от {oldPotatoOwner.Data.PlayerName} к {newPotatoOwner.Data.PlayerName}");
							break;
						}
					}
				}
			}
		}
        private static void UpdateFreezeTagMode()
		{
			if (!_freezeTagGameActive) return;
			if (HudManager.Instance.IsIntroDisplayed) return;

			_freezeTagGlobalTimer += Time.deltaTime;

			// 1. СТАДИЯ НАЧАЛА
			if (!_freezeTagStarted)
			{
				// Прошло 10 секунд — выбираем случайных Салок
				List<PlayerControl> pool = new List<PlayerControl>();
				foreach (var p in GameData.Instance.AllPlayers)
				{
					if (p != null && !p.IsDead && p.Object != null) pool.Add(p.Object);
				}

				if (pool.Count > 0)
				{
					// Защита от переполнения (чтобы не сделать салок больше, чем игроков в лобби)
					int targetAmount = Math.Min(TaggerCount, pool.Count - 1);
					if (targetAmount <= 0) targetAmount = 1;

					for (int i = 0; i < targetAmount; i++)
					{
						int randIndex = UnityEngine.Random.Range(0, pool.Count);
						PlayerControl pickedTagger = pool[randIndex];
						
						TaggerIds.Add(pickedTagger.PlayerId);
						pool.RemoveAt(randIndex);

						SetPlayerColorSecure(pickedTagger, 0); // Красный цвет
						PlayerCooldowns[pickedTagger.PlayerId] = 5f; // Кулдаун на салку
						UnityEngine.Debug.Log($"[MMPuL] Игрок {pickedTagger.Data.PlayerName} стал Салкой.");
					}

					// Все остальные гарантированно остаются Лаймовыми
					foreach (var crew in pool)
					{
						SetPlayerColorSecure(crew, 11);
					}

					_freezeTagStarted = true;
				}
				return;
			}

			// Условие победы Мирных: Время вышло
			if (_freezeTagGlobalTimer >= (FreezeMatchDuration + 10f)) // Время матча + 10 секунд задержки старта
			{
				_freezeTagGameActive = false;
				UnityEngine.Debug.Log("[MMPuL] Время вышло! Мирные победили!");
				Coroutines.Instance.CoEndGameStart(false, GM.FreezeTag);
				return;
			}

			var allPlayers = GameData.Instance.AllPlayers;
			
			// Проверяем, остались ли живые салки
			bool activeTaggersLeft = false;

			for (int i = 0; i < allPlayers.Count; i++)
			{
				var p = allPlayers[i];

				if (p == null || p.Object == null || p.IsDead || p.Disconnected)
					continue;

				if (TaggerIds.Contains(p.PlayerId))
				{
					activeTaggersLeft = true;
					break;
				}
			}

			// Если все салки вышли или погибли — побеждают мирные
			if (!activeTaggersLeft && _freezeTagStarted)
			{
				_freezeTagGameActive = false;

				UnityEngine.Debug.Log("[MMPuL] Все салки вышли из игры, мирные победили.");

				Coroutines.Instance.CoEndGameStart(false, GM.FreezeTag);
				return;
			}
			
			
			// 2. ТИК ТАЙМЕРОВ КУЛДАУНОВ ИГРОКОВ
			for (int i = 0; i < allPlayers.Count; i++)
			{
				var p = allPlayers[i];
				if (p == null || p.Object == null || p.IsDead) continue;

				byte pid = p.PlayerId;
				if (PlayerCooldowns.ContainsKey(pid) && PlayerCooldowns[pid] > 0f)
				{
					PlayerCooldowns[pid] -= Time.deltaTime;
				}
			}

			// 3. ТИК ТАЙМЕРОВ ЗАМЕРЗАНИЯ (Смерть во льду)
			bool activeCrewmatesLeft = false;

			for (int i = 0; i < allPlayers.Count; i++)
			{
				var p = allPlayers[i];
				if (p == null || p.Object == null || p.IsDead) continue;

				byte pid = p.PlayerId;
				int color = GetPlayerColor(p.Object);

				if (color == 10) // Игрок заморожен
				{
					if (!FrozenTimers.ContainsKey(pid)) FrozenTimers[pid] = 0f;
					FrozenTimers[pid] += Time.deltaTime;

					if (FrozenTimers[pid] >= FreezeDeathTime)
					{
						// Игрок окончательно замерз — уничтожаем его
						UnityEngine.Debug.Log($"[MMPuL] {p.PlayerName} замерз насмерть.");

						p.Object.RpcSetRole(RoleTypes.CrewmateGhost, true);
						if (p.Object == PlayerControl.LocalPlayer) {
							GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, 3f); }
						else {
							IGameOptions privateOptions = CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
							privateOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, 3f);
							CustomNetworkHelper.SendPrivateOptions(privateOptions, p.Object.OwnerId); }
						FrozenTimers.Remove(pid);
						continue;
					}
				}
				else if (color == 11 && !TaggerIds.Contains(pid) && !p.Disconnected)
				{
					// Нашли хотя бы одного активного живого мирного игрока
					activeCrewmatesLeft = true;
				}
			}

			// Условие победы Салок: Активных мирных больше нет
			if (!activeCrewmatesLeft && _freezeTagStarted)
			{
				_freezeTagGameActive = false;
				UnityEngine.Debug.Log("[MMPuL] Все мирные заморожены! Салки победили!");
				Coroutines.Instance.CoEndGameStart(true, GM.FreezeTag);
				return;
			}

			// 4. ДИНАМИКА КАСАНИЙ (Заморозка и Разморозка)
			for (int i = 0; i < allPlayers.Count; i++)
			{
				var p1 = allPlayers[i];
				if (p1 == null || p1.Object == null || p1.IsDead) continue;

				bool isP1Tagger = TaggerIds.Contains(p1.PlayerId);
				int p1Color = GetPlayerColor(p1.Object);

				for (int j = i + 1; j < allPlayers.Count; j++)
				{
					var p2 = allPlayers[j];
					if (p2 == null || p2.Object == null || p2.IsDead) continue;

					bool isP2Tagger = TaggerIds.Contains(p2.PlayerId);
					int p2Color = GetPlayerColor(p2.Object);

					// СИТУАЦИЯ А: Салка касается активного мирного (11) -> ЗАМОРОЗКА
					if ((isP1Tagger && !isP2Tagger && p2Color == 11) || (isP2Tagger && !isP1Tagger && p1Color == 11))
					{
						// Проверяем дистанцию, стены и состояние (вентиляция/лестницы/платформы)
						if (IsInRange(p1.Object, p2.Object, FreezeDistance))
						{
							var tagger = isP1Tagger ? p1 : p2;
							var crew = isP1Tagger ? p2 : p1;

							float cd = 0f;
							PlayerCooldowns.TryGetValue(tagger.PlayerId, out cd);
							
							if (cd <= 0f)
							{
								SetPlayerColorSecure(crew.Object, 10); // Превращаем в ледышку (Голубой)
								PlayerCooldowns[tagger.PlayerId] = TaggerFreezeCooldown; // Кулдаун на салку
								PlayerCooldowns[crew.PlayerId] = 9999f; // Блокируем замороженного намертво
								FrozenTimers[crew.PlayerId] = 0f; // Сбрасываем таймер жизни во льду
								UnityEngine.Debug.Log($"[MMPuL] {tagger.PlayerName} заморозил {crew.PlayerName}");
							}
						}
					}

					// СИТУАЦИЯ Б: Активный мирный (11) касается Замороженного (10) -> РАЗМОРОЗКА
					if ((p1Color == 11 && p2Color == 10) || (p2Color == 11 && p1Color == 10))
					{
						var helper = (p1Color == 11) ? p1 : p2;
						var frozen = (p1Color == 10) ? p1 : p2;

						// Салки не могут размораживать
						if (TaggerIds.Contains(helper.PlayerId)) continue; 

						// Проверяем дистанцию, стены и состояние для помощи
						if (IsInRange(p1.Object, p2.Object, FreezeDistance))
						{
							float cd = 0f;
							PlayerCooldowns.TryGetValue(helper.PlayerId, out cd);

							if (cd <= 0f)
							{
								SetPlayerColorSecure(frozen.Object, 11); // Размораживаем (обратно в Лайм)
								PlayerCooldowns[helper.PlayerId] = CrewUnfreezeCooldown; // Спасителю — стандартный кулдаун
								PlayerCooldowns[frozen.PlayerId] = CrewUnfreezeCooldown;
								FrozenTimers.Remove(frozen.PlayerId); // Удаляем из списка замерзающих
								UnityEngine.Debug.Log($"[MMPuL] {helper.PlayerName} разморозил {frozen.PlayerName}");
								break;
							}
						}
					}
				}
			}
		}
		private static void UpdateTrafficLightMode()
		{
			if (!_trafficGameActive) return;
			if (HudManager.Instance.IsIntroDisplayed) return;
			_trafficStateTimer += Time.deltaTime;
			_trafficGlobalTimer += Time.deltaTime;
			if (_trafficGlobalTimer >= TrafficMatchDuration)
			{
				_trafficGameActive = false;
				UnityEngine.Debug.Log("[MMPuL] Время вышло!");
				Coroutines.Instance.CoEndGameStart(true, GM.Traffic);
				return;
			}
			// --- 1. АВТОМАТ СВЕТОФОРА (ПЕРЕКЛЮЧЕНИЕ СОСТОЯНИЙ) ---
			if (CurrentTrafficState == TrafficState.Green)
			{
				if (_trafficStateTimer >= TrafficGreenDuration)
				{
					CurrentTrafficState = TrafficState.Yellow;
					_trafficStateTimer = 0f;

					// Перекрашиваем всех активных игроков без выполненных задач в Желтый (5)
					foreach (var p in GameData.Instance.AllPlayers)
					{
						if (p != null && p.Object != null && !p.IsDead && p.RoleType != RoleTypes.CrewmateGhost && !TrafficCompletedPlayers.Contains(p.PlayerId))
						{
							SetPlayerColorSecure(p.Object, 5);
						}
					}
				}
			}
			else if (CurrentTrafficState == TrafficState.Yellow)
			{
				if (_trafficStateTimer >= TrafficYellowDuration)
				{
					CurrentTrafficState = TrafficState.Red;
					_trafficStateTimer = 0f;
					_trafficRedGraceTimer = 0f;
					_trafficGraceActive = true; // Включаем временный буфер защиты от рассинхрона
					TrafficRedPositions.Clear();

					// Перекрашиваем в Красный (0) и фиксируем их текущие координаты
					foreach (var p in GameData.Instance.AllPlayers)
					{
						if (p != null && p.Object != null && !p.IsDead && p.RoleType != RoleTypes.CrewmateGhost && !TrafficCompletedPlayers.Contains(p.PlayerId))
						{
							SetPlayerColorSecure(p.Object, 0);
							TrafficRedPositions[p.PlayerId] = p.Object.transform.position;
						}
					}
				}
			}
			else if (CurrentTrafficState == TrafficState.Red)
			{
				// Если мы только что перешли в красный свет, запускаем таймер задержки
				if (!IsRedLightActive)
				{
					_trafficRedGraceTimer += Time.deltaTime;

					// Если задержка прошла, фиксируем позицию и включаем "режим убийства"
					if (_trafficRedGraceTimer >= TrafficRedDelay)
					{
						IsRedLightActive = true;
						TrafficRedPositions.Clear();
						
						foreach (var p in GameData.Instance.AllPlayers)
						{
							if (p != null && p.Object != null && !p.IsDead && !TrafficCompletedPlayers.Contains(p.PlayerId))
							{
								TrafficRedPositions[p.PlayerId] = p.Object.transform.position;
							}
						}
					}
				}
				else
				{
					// РЕЖИМ УБИЙСТВА: Проверяем движение только если IsRedLightActive == true
					foreach (var p in GameData.Instance.AllPlayers)
					{
						if (p == null || p.Object == null || p.IsDead || TrafficCompletedPlayers.Contains(p.PlayerId)) continue;

						if (TrafficRedPositions.ContainsKey(p.PlayerId))
						{
							// Проверка дистанции от ЗАФИКСИРОВАННОЙ позиции
							if (Vector2.Distance(TrafficRedPositions[p.PlayerId], p.Object.transform.position) > 1.0f)
							{
								p.Object.RpcSetRole(RoleTypes.CrewmateGhost, true);
							}
						}
					}
				}

				// Переключение обратно на зеленый (если время вышло)
				if (_trafficStateTimer >= TrafficRedDuration)
				{
					CurrentTrafficState = TrafficState.Green;
					_trafficStateTimer = 0f;
					IsRedLightActive = false; // Отключаем проверку движения
					_trafficRedGraceTimer = 0f;
					TrafficRedPositions.Clear();

					// Возвращаем всем лаймовый (11)
					foreach (var p in GameData.Instance.AllPlayers)
					{
						if (p != null && p.Object != null && !p.IsDead && !TrafficCompletedPlayers.Contains(p.PlayerId))
						{
							SetPlayerColorSecure(p.Object, 11);
						}
					}
				}
			}

			// --- 2. ПРОВЕРКА ДВИЖЕНИЯ И ВЫПОЛНЕНИЯ ЗАДАНИЙ ---
			int alivePlayersCount = 0;
			int completedPlayersCount = 0;

			foreach (var p in GameData.Instance.AllPlayers)
			{
				if (p == null || p.Object == null || p.Disconnected) continue;

				// Игнорируем тех, кто уже мертв или является призраком
				bool isGhost = p.IsDead || p.RoleType == RoleTypes.CrewmateGhost;
				if (isGhost) continue;

				alivePlayersCount++;
				// Проверяем, выполнил ли игрок задания, учитывая специфику "Светофора"
				bool HasCompletedTasks(PlayerControl p)
				{
					// Если список задач пуст или null - считаем, что задания еще не "выполнены" для режима
					if (p.Data.Tasks == null || p.Data.Tasks.Count == 0) return false;
					
					// Используем твой метод, но с защитой от пустого списка
					return p.AllTasksCompleted(); 
				}

				// ... и в цикле проверки игроков:
				bool isDone = HasCompletedTasks(p.Object);
				// Проверяем выполнение всех тасков с помощью встроенного метода игры
				if (isDone)
				{
					completedPlayersCount++;
					if (!TrafficCompletedPlayers.Contains(p.PlayerId))
					{
						TrafficCompletedPlayers.Add(p.PlayerId);
						SetPlayerColorSecure(p.Object, 10); // Становится голубым и получает иммунитет
						UnityEngine.Debug.Log($"[MMPuL] {p.PlayerName} выполнил все задания и спасся!");
						// ЕСЛИ ВКЛЮЧЕН РЕЖИМ ТОЛЬКО ОДНОГО ПОБЕДИТЕЛЯ
						if (_trafficOnlyOne)
						{
							_trafficGameActive = false;
							UnityEngine.Debug.Log($"[MMPuL] {p.PlayerName} победил первым!");
							Coroutines.Instance.CoEndGameStart(true, GM.Traffic);
							return;
						}
					}
					continue; 
				}

				// Если горит Красный свет и буфер задержки рассинхрона истек — проверяем на движение
				if (CurrentTrafficState == TrafficState.Red && !_trafficGraceActive)
				{
					if (TrafficRedPositions.ContainsKey(p.PlayerId))
					{
						Vector2 originalPos = TrafficRedPositions[p.PlayerId];
						Vector2 currentPos = p.Object.transform.position;

						// Если игрок вышел за пределы радиуса в 1 единицу — превращаем в призрака
						if (Vector2.Distance(originalPos, currentPos) > 1.0f)
						{
							UnityEngine.Debug.Log($"[MMPuL] Игрок {p.PlayerName} двигался на красный свет!");
							p.Object.RpcSetRole(RoleTypes.CrewmateGhost, true);
						}
					}
				}
			}

			// --- 3. УСЛОВИЯ ЗАВЕРШЕНИЯ МАТЧА ---
			if (alivePlayersCount == 0) // Никто не выжил
			{
				_trafficGameActive = false;
				Coroutines.Instance.CoEndGameStart(true, GM.Traffic);
			}
			else if (!_trafficOnlyOne && completedPlayersCount == alivePlayersCount) // Все выжившие выполнили квесты
			{
				_trafficGameActive = false;
				Coroutines.Instance.CoEndGameStart(true, GM.Traffic);
			}
		}
		private static void UpdateCopsAndRobbersMode()
		{
			if (!_copsGameActive) return;
			bool allJailed = true;
			bool anyRobberFree = false;
			bool allTasksDone = true;

			var players = GameData.Instance.AllPlayers;
			_copsGlobalTimer += Time.deltaTime;
			
			// 1. Условие победы: Время вышло -> Копы победили
			if (_copsGlobalTimer >= CopsMatchDuration)
			{
				_copsGameActive = false;
				Coroutines.Instance.CoEndGameStart(false, GM.CNR);
				UnityEngine.Debug.Log("[MMPuL] Время вышло!");
				return;
			}
			if (_copsGlobalTimer >= 10f && !_copsTeleported)
			{
				_copsTeleported = true;
				
				foreach (var p in GameData.Instance.AllPlayers)
				{
					// Проверка на валидность игрока
					if (p == null || p.Object == null || p.Disconnected) continue;

					// Игнорируем мертвых или призраков
					if (p.IsDead || p.RoleType == RoleTypes.CrewmateGhost) continue;

					PlayerControl pc = p.Object;
					int color = GetPlayerColor(pc);
					
					if (color == 1)
					{
						int mapId = GameManager.Instance.LogicOptions.MapId;
						int maxVents = mapId switch { 0 => 13, 1 => 11, 2 => 11, 3 => 13, 4 => 11, 5 => 9, _ => 11 };
						int ventId = UnityEngine.Random.Range(0, maxVents);
						
						pc.MyPhysics.RpcBootFromVent(ventId);
					}
				}
			}
			if (_copsGlobalTimer >= 11f && !_copsReady)
			{
				_copsReady = true;
			}

			// 2. Условие победы: Все преступники в тюрьме -> Копы победили
			// 3. Условие победы: Все задачи выполнены -> Преступники победили
			

			// Вспомогательная функция для проверки задач (как в Светофоре)
			bool HasCompletedTasks(PlayerControl p)
			{
				// Если список задач пуст или null - считаем, что задания еще не "выполнены" 
				// (это защищает от преждевременного завершения игры при старте)
				if (p.Data.Tasks == null || p.Data.Tasks.Count == 0) return false;
				
				// Используем встроенный метод игры
				return p.AllTasksCompleted(); 
			}

			// Основной цикл проверки
			foreach (var p in GameData.Instance.AllPlayers)
			{
				// Проверка на валидность игрока
				if (p == null || p.Object == null || p.Disconnected) continue;

				// Игнорируем мертвых или призраков
				if (p.IsDead || p.RoleType == RoleTypes.CrewmateGhost) continue;

				PlayerControl pc = p.Object;
				int color = GetPlayerColor(pc);
				
				if (color == 6) // Преступник
				{
					allJailed = false;
					anyRobberFree = true;

					// Если хотя бы один преступник НЕ выполнил задачи, то allTasksDone становится false
					if (!HasCompletedTasks(pc))
					{
						allTasksDone = false;
					}
				}
			}

			if (allTasksDone && anyRobberFree)
			{
				_copsGameActive = false;
				Coroutines.Instance.CoEndGameStart(false, GM.CNR);
				UnityEngine.Debug.Log("[MMPuL] Все задания выполнены");
				return;
			}
			if (allJailed && players.Count > 1)
			{
				_copsGameActive = false;
				Coroutines.Instance.CoEndGameStart(true, GM.CNR);
				UnityEngine.Debug.Log("[MMPuL] Все пойманы");
				return;
			}

			// 4. Логика поимки и спасения
			foreach (var p1 in players)
			{
				if (!_copsReady) continue;
				if (p1 == null || p1.Object == null || p1.IsDead) continue;
				int color1 = GetPlayerColor(p1.Object);

				foreach (var p2 in players)
				{
					if (p1 == p2 || p2 == null || p2.Object == null || p2.IsDead) continue;
					int color2 = GetPlayerColor(p2.Object);

					// 1. Коп (1) ловит Преступника (6)
					if (color1 == 1 && color2 == 6)
					{
						// Проверяем дистанцию, стены, вентиляции и лестницы
						if (IsInRange(p1.Object, p2.Object, CopsCatchDistance))
						{
							float currentTime = Time.time;
							float lastCatchTime = 0f;
							
							// Получаем время последней поимки этого копа
							if (_copCatchCooldowns.TryGetValue(p1.PlayerId, out lastCatchTime))
							{
								// Использован TryGetValue для более чистой работы со словарем
							}

							// Если прошло больше времени, чем CopsCatchCooldownDuration
							if (currentTime - lastCatchTime >= CopsCatchCooldownDuration)
							{
								JailPlayer(p2.Object); // Ловим и сажаем в тюрьму
								_copCatchCooldowns[p1.PlayerId] = currentTime; // Обновляем время поимки
							}
						}
					}
					// 2. Преступник (6) спасает Преступника в тюрьме (5)
					else if (color1 == 6 && color2 == 5)
					{
						// Проверяем дистанцию спасения (0.5f) и отсутствие стен между ними
						if (IsInRange(p1.Object, p2.Object, 0.5f))
						{
							UnjailPlayer(p2.Object); // Освобождаем из тюрьмы
						}
					}
				}
			}
		}

		private static void JailPlayer(PlayerControl p)
		{
			if (IsInJail.ContainsKey(p.PlayerId) && IsInJail[p.PlayerId]) return;
			
			IsInJail[p.PlayerId] = true;
			SetPlayerColorSecure(p, 5); // Желтый
			
			// Телепорт на случайный люк
			int mapId = GameManager.Instance.LogicOptions.MapId;
			int maxVents = mapId switch { 0 => 13, 1 => 11, 2 => 11, 3 => 13, 4 => 11, 5 => 9, _ => 11 };
			int ventId = UnityEngine.Random.Range(0, maxVents);
			
			p.MyPhysics.RpcBootFromVent(ventId);
			Coroutines.Instance.CoVentDesyncFixStart(p, ventId);
		}

		private static void UnjailPlayer(PlayerControl p)
		{
			if (!IsInJail.ContainsKey(p.PlayerId) || !IsInJail[p.PlayerId]) return;
			
			IsInJail[p.PlayerId] = false;
			SetPlayerColorSecure(p, 6); // Черный
		}
		
		// Безопасное получение цвета игрока из нашего личного словаря хоста
        private static int GetPlayerColor(PlayerControl player)
        {
            if (player == null) return -1;

            if (TrackedColors.ContainsKey(player.PlayerId))
            {
                return TrackedColors[player.PlayerId];
            }

            return 10; // Если данных нет, по умолчанию считаем голубым
        }

        // Метод, который меняет цвет в сети и обновляет наш словарь
        private static void SetPlayerColorSecure(PlayerControl player, byte colorId)
        {
            if (player == null) return;

            try
            {
				bool isMe = player.PlayerId == PlayerControl.LocalPlayer.PlayerId;
				if (colorId == 2)
				{
					if (isMe)
					{
						GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(FloatOptionNames.CrewLightMod, MultiModePlugin.ZombieVisionSetting);
						GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, MultiModePlugin.ZombieSpeedSetting);
					}
					else
					{
						IGameOptions privateOptions = CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);

						privateOptions.SetFloat(FloatOptionNames.CrewLightMod, MultiModePlugin.ZombieVisionSetting); // Ослепление
						privateOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, MultiModePlugin.ZombieSpeedSetting); // Динамическая скорость из GUI!

						CustomNetworkHelper.SendPrivateOptions(privateOptions, player.OwnerId);
					}
				}
				// --- ЛОГИКА СКОРОСТИ ДЛЯ HOT POTATO ---
				if (GameModeTab == 4)
				{
					// Получаем базовую скорость лобби из бэкапа (если его нет, берем текущую)
					float baseSpeed = MultiModePlugin.SavedLobbyOptionsBackup != null 
						? MultiModePlugin.SavedLobbyOptionsBackup.GetFloat(FloatOptionNames.PlayerSpeedMod) 
						: GameManager.Instance.LogicOptions.currentGameOptions.GetFloat(FloatOptionNames.PlayerSpeedMod);

					if (colorId == 4) // СТАЛ КАРТОШКОНОСИТЕЛЕМ (+20% к скорости)
					{
						float targetSpeed = Math.Min(baseSpeed * 1.25f, 3.0f);; 

						if (isMe)
						{
							// Меняем себе локально без сети
							GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, targetSpeed);
						}
						else
						{
							// Шлем приватный пакет другому игроку
							IGameOptions privateOptions = CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
							privateOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, targetSpeed);
							CustomNetworkHelper.SendPrivateOptions(privateOptions, player.OwnerId);
						}
					}
					else if (colorId == 10) // СБРОСИЛ КАРТОШКУ (Возвращаем обычную скорость)
					{
						if (isMe)
						{
							// Возвращаем себе базовую скорость локально
							GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, baseSpeed);
						}
						else
						{
							// Возвращаем базовую скорость другому игроку через приватный пакет
							IGameOptions privateOptions = CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
							privateOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, baseSpeed);
							CustomNetworkHelper.SendPrivateOptions(privateOptions, player.OwnerId);
						}
					}
				}
				// --- ЛОГИКА СКОРОСТИ ДЛЯ FREEZE TAG ---
				if (GameModeTab == 5)
				{
					float baseSpeed = MultiModePlugin.SavedLobbyOptionsBackup != null 
						? MultiModePlugin.SavedLobbyOptionsBackup.GetFloat(FloatOptionNames.PlayerSpeedMod) 
						: GameManager.Instance.LogicOptions.currentGameOptions.GetFloat(FloatOptionNames.PlayerSpeedMod);

					float targetSpeed = baseSpeed;

					if (colorId == 0) // Салка (Красный)
					{
						targetSpeed = Math.Min(baseSpeed * TaggerSpeedMod, 3.0f);
					}
					else if (colorId == 10) // Заморожен (Голубой) -> Ставим скорость в 0.0
					{
						targetSpeed = 0.1e-10f;
					}
					else if (colorId == 11) // Обычный активный мирный (Лаймовый)
					{
						targetSpeed = baseSpeed;
					}

					if (isMe)
					{
						GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, targetSpeed);
					}
					else
					{
						IGameOptions privateOptions = CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
						privateOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, targetSpeed);
						CustomNetworkHelper.SendPrivateOptions(privateOptions, player.OwnerId);
					}
				}
				if (GameModeTab == 8)
				{
					float baseSpeed = MultiModePlugin.SavedLobbyOptionsBackup != null 
						? MultiModePlugin.SavedLobbyOptionsBackup.GetFloat(FloatOptionNames.PlayerSpeedMod) 
						: GameManager.Instance.LogicOptions.currentGameOptions.GetFloat(FloatOptionNames.PlayerSpeedMod);

					float targetSpeed = baseSpeed;

					if (colorId == 1) // Салка (Красный)
					{
						targetSpeed = Math.Min(baseSpeed * 1.2f, 3.0f);
					}
					else if (colorId == 5)
					{
						targetSpeed = 0.1e-10f;
					}
					else if (colorId == 6)
					{
						targetSpeed = baseSpeed;
					}

					if (isMe)
					{
						GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, targetSpeed);
					}
					else
					{
						IGameOptions privateOptions = CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
						privateOptions.SetFloat(FloatOptionNames.PlayerSpeedMod, targetSpeed);
						CustomNetworkHelper.SendPrivateOptions(privateOptions, player.OwnerId);
					}
				}
				player.RpcSetColor(colorId); // Отправляем RPC пакет всем игрокам
				UnityEngine.Debug.Log($"[MMPuL] {player.Data.PlayerName} окрашен в {colorId}");
                TrackedColors[player.PlayerId] = colorId; // Записываем в память мода
            }
            catch (Exception e)
            {
                UnityEngine.Debug.Log("[MMPuL] SCS Error: " + e.Message);
            }
        }
		
		// Патч 1: Запрещаем игре автоматически завершаться по ванильным правилам (например, когда предателей нет)
		[HarmonyPatch(typeof(LogicGameFlowNormal), nameof(LogicGameFlowNormal.CheckEndCriteria))]
		public static class EndCriteriaPatch
		{
			[HarmonyPrefix]
			public static bool Prefix()
			{
				// Если запущен наш кастомный режим — полностью отключаем ванильный подсчет побед
				if (GameModeTab == 3 || GameModeTab == 4 || GameModeTab == 5 || GameModeTab == 6 || GameModeTab == 8 || GameModeTab == 9)
				{
					return false;     // Пропускаем оригинальный метод
				}
				if (GameModeTab == 7)
				{
					if (IsTeamFFAActive)
					{
						HashSet<int> aliveTeams = new HashSet<int>();

						foreach (PlayerControl player in PlayerControl.AllPlayerControls)
						{
							if (player == null || player.Data == null || player.Data.Disconnected || player.Data.IsDead)
								continue;

							if (playerTeams.TryGetValue(player.PlayerId, out int teamId))
							{
								aliveTeams.Add(teamId);

								// Если в живых ещё как минимум 2 разные команды — игра продолжается
								if (aliveTeams.Count > 1)
									return false;
							}
						}

						if (aliveTeams.Count == 1)
						{
							foreach (int id in aliveTeams)
							{
								MultiModePlugin.WinningTeamId = id;
							}
							Coroutines.Instance.CoEndGameStart(true, GM.FFA);
						}
						else
						{
							// Все погибли одновременно — явной победившей команды нет
							MultiModePlugin.WinningTeamId = -1;
							Coroutines.Instance.CoEndGameStart(true, GM.FFA);
						}
						return false;
					}
					else
					{
						// Классический FFA (каждый сам за себя)
						int alivePlayers = 0;

						foreach (PlayerControl player in PlayerControl.AllPlayerControls)
						{
							if (player != null && player.Data != null && !player.Data.Disconnected && !player.Data.IsDead)
							{
								alivePlayers++;

								if (alivePlayers > 1)
									return false;
							}
						}

						if (alivePlayers <= 1)
						{
							Coroutines.Instance.CoEndGameStart(true, GM.FFA);
						}
						return false;
					}
				}

				if (GameModeTab == 10)
				{
					int alivePlayers = 0;

					foreach (PlayerControl player in PlayerControl.AllPlayerControls)
					{
						if (!player.Data.IsDead)
						{
							alivePlayers++;

							if (alivePlayers > 1)
								return false;
						}
					}
					if (alivePlayers <= 1)
					{
						Coroutines.Instance.CoEndGameStart(true, GM.Hitman, 2f);
					}
					return false;
				}
				return true;
			}
		}
		[HarmonyPatch(typeof(LogicGameFlowHnS), nameof(LogicGameFlowHnS.CheckEndCriteria))]
		public static class HnSEndCriteriaPatch
		{
			[HarmonyPrefix]
			public static bool Prefix()
			{
				// Если запущен наш кастомный режим — полностью отключаем ванильный подсчет побед
				if (GameModeTab == 3 || GameModeTab == 4 || GameModeTab == 5 || GameModeTab == 6 || GameModeTab == 8 || GameModeTab == 9)
				{
					return false;     // Пропускаем оригинальный метод
				}
				if (GameModeTab == 7)
				{
					if (IsTeamFFAActive)
					{
						HashSet<int> aliveTeams = new HashSet<int>();

						foreach (PlayerControl player in PlayerControl.AllPlayerControls)
						{
							if (player == null || player.Data == null || player.Data.Disconnected || player.Data.IsDead)
								continue;

							if (playerTeams.TryGetValue(player.PlayerId, out int teamId))
							{
								aliveTeams.Add(teamId);

								// Если в живых ещё как минимум 2 разные команды — игра продолжается
								if (aliveTeams.Count > 1)
									return false;
							}
						}

						if (aliveTeams.Count == 1)
						{
							foreach (int id in aliveTeams)
							{
								MultiModePlugin.WinningTeamId = id;
							}
							Coroutines.Instance.CoEndGameStart(true, GM.FFA);
						}
						else
						{
							// Все погибли одновременно — явной победившей команды нет
							MultiModePlugin.WinningTeamId = -1;
							Coroutines.Instance.CoEndGameStart(true, GM.FFA);
						}
						return false;
					}
					else
					{
						// Классический FFA (каждый сам за себя)
						int alivePlayers = 0;

						foreach (PlayerControl player in PlayerControl.AllPlayerControls)
						{
							if (player != null && player.Data != null && !player.Data.Disconnected && !player.Data.IsDead)
							{
								alivePlayers++;

								if (alivePlayers > 1)
									return false;
							}
						}

						if (alivePlayers <= 1)
						{
							Coroutines.Instance.CoEndGameStart(true, GM.FFA);
						}
						return false;
					}
				}

				if (GameModeTab == 10)
				{
					int alivePlayers = 0;

					foreach (PlayerControl player in PlayerControl.AllPlayerControls)
					{
						if (!player.Data.IsDead)
						{
							alivePlayers++;

							if (alivePlayers > 1)
								return false;
						}
					}
					if (alivePlayers <= 1)
					{
						Coroutines.Instance.CoEndGameStart(true, GM.Hitman, 2f);
					}
					return false;
				}
				return true;
			}
		}

		// Патч 2: Запрещаем репортить трупы в наших аркадных режимах
		[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.ReportDeadBody))]
		public static class DisableReportPatch
		{
			public static bool Prefix()
			{
				if (SSPartyEveryMode)
				{
					if (IsSSPartyActive) {Coroutines.Instance.CoSSPartyStart(PlayerControl.AllPlayerControls[UnityEngine.Random.Range(0, PlayerControl.AllPlayerControls.Count)]);}
					if (IsSSPartySwapActive) {Coroutines.Instance.CoSSPartySwapStart();}
				}
				else if (IsSSPartyActive || IsSSPartySwapActive)
				{
					Coroutines.Instance.CoSSPartyGhostBackStart();
				}
				// Если идет кастомная мини-игра, нажатие на Report просто игнорируется
				if (MiniGameSchoolActive || MiniGameCloneActive || GameModeTab == 3 || GameModeTab == 4 || GameModeTab == 5 || GameModeTab == 6 || GameModeTab == 7 || GameModeTab == 8 || GameModeTab == 9 || GameModeTab == 10)
				{
					return false; // Запретить репорт
				}
				return true;
			}
		}
		[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.CloseDoorsOfType))]
		public static class DisableCloseDoors
		{
			static bool Prefix()
			{
				if (GameModeTab != 1) {return false;}
				if (MiniGameCloneActive || MiniGameSchoolActive) return false;
				return true;
			}
		}
		[HarmonyPatch(typeof(SabotageSystemType), nameof(SabotageSystemType.UpdateSystem))]
		public static class DisableSabotages
		{
			static bool Prefix()
			{
				if (GameModeTab != 1) {return false;}
				if (MiniGameCloneActive || MiniGameSchoolActive) return false;
				return true;
			}
		}
		[HarmonyPatch(typeof(Vent), nameof(Vent.EnterVent))]
		public static class EnterVentPatch
		{
			static void Postfix(Vent __instance, PlayerControl pc)
			{
				if (pc.Data.Role.IsImpostor)
				{
					if (MiniGameCloneActive || MiniGameSchoolActive) pc.MyPhysics.RpcBootFromVent(__instance.Id);
				}
				if (GameModeTab != 1 && GameModeTab != 2)
				{
					pc.MyPhysics.RpcBootFromVent(__instance.Id);
				}
			}
		}
		[HarmonyPatch(typeof(PlayerPhysics), nameof(PlayerPhysics.ClimbLadder))]
		public class ClimbLadderPatch
		{
			static void Prefix(PlayerPhysics __instance)
			{
				if (!AmongUsClient.Instance.AmHost)
					return;
				
				PlayerControl player = __instance.myPlayer;

				if (player == null)
					return;
				if (!NoImpLadderDChance && player.Data.Role.IsImpostor) return;
				if (UnityEngine.Random.value < ChanceofDeath / 100f)
				{
					UnityEngine.Debug.Log($"[MMPuL] {player.Data.PlayerName} сдох от лестницы");
					player.RpcSetRole(RoleTypes.CrewmateGhost, true);
				}
			}
		}
		[HarmonyPatch(typeof(NumberOption), nameof(NumberOption.Increase))]
		public static class IncreasePatch
		{
			public static bool Prefix(NumberOption __instance)
			{
				// if (GameOptionsManager.Instance.CurrentGameOptions.GameMode != GameModes.HideNSeek &&
					// __instance.Title is StringNames.GameNumImpostors or StringNames.GamePlayerSpeed) return true;
				
				if (!Input.GetKey(KeyCode.LeftShift) &&
					!Input.GetKey(KeyCode.RightShift) &&
					!Input.GetKey(KeyCode.LeftControl) &&
					!Input.GetKey(KeyCode.RightControl)) return true;
				float step = 0.05f;
				if (__instance.Increment >= 1f && __instance.Title != StringNames.GameKillCooldown) step = 1f;
				__instance.Value += step;
				__instance.Value = Mathf.Min(__instance.Value, __instance.ValidRange.max);
				if (__instance.Value == 0.05f && __instance.Title == StringNames.GameKillCooldown) __instance.Value = 2.50f;
				__instance.UpdateValue();
				__instance.OnValueChanged.Invoke(__instance);
				__instance.AdjustButtonsActiveState();
				return false;
			}
		}
		[HarmonyPatch(typeof(NumberOption), nameof(NumberOption.Decrease))]
		public static class DecreasePatch
		{
			public static bool Prefix(NumberOption __instance)
			{
				// if (GameOptionsManager.Instance.CurrentGameOptions.GameMode != GameModes.HideNSeek &&
					// __instance.Title is StringNames.GameNumImpostors or StringNames.GamePlayerSpeed) return true;

				if (!Input.GetKey(KeyCode.LeftShift) &&
					!Input.GetKey(KeyCode.RightShift) &&
					!Input.GetKey(KeyCode.LeftControl) &&
					!Input.GetKey(KeyCode.RightControl)) return true;
				float step = 0.05f;
				if (__instance.Increment >= 1f && __instance.Title != StringNames.GameKillCooldown) step = 1f;
				__instance.Value -= step;
				__instance.Value = Mathf.Max(__instance.Value, __instance.ValidRange.min);
				
				__instance.UpdateValue();
				__instance.OnValueChanged.Invoke(__instance);
				__instance.AdjustButtonsActiveState();
				return false;
			}
		}
		[HarmonyPatch(typeof(NumberOption), nameof(NumberOption.Initialize))]
		public static class InitializePatch
		{
			public static void Postfix(NumberOption __instance)
			{
				// if (GameOptionsManager.Instance.CurrentGameOptions.GameMode != GameModes.HideNSeek && __instance.Title is StringNames.GameNumImpostors or StringNames.GamePlayerSpeed) return;
				
				if (__instance.Title == StringNames.GameKillCooldown)
					__instance.ValidRange = new FloatRange(0.05f,__instance.ValidRange.max);
				
				if (__instance.Title == StringNames.ViperDissolveTime ||
					__instance.Title == StringNames.ScientistCooldown ||
					__instance.Title == StringNames.ScientistBatteryCharge ||
					__instance.Title == StringNames.PhantomDuration
					) __instance.ValidRange = new FloatRange(1f,__instance.ValidRange.max);
				
				if (__instance.Title == StringNames.GuardianAngelCooldown ||
					__instance.Title == StringNames.EngineerCooldown ||
					__instance.Title == StringNames.PhantomCooldown ||
					__instance.Title == StringNames.ShapeshifterCooldown ||
					__instance.Title == StringNames.TrackerCooldown ||
					__instance.Title == StringNames.TrackerDuration
					) __instance.ValidRange = new FloatRange(0f,__instance.ValidRange.max);
				
				if (__instance.Title == StringNames.GuardianAngelDuration)
					__instance.ValidRange = new FloatRange(1f,60f);
				
				if (__instance.Title == StringNames.MaxVentUses ||
					__instance.Title == StringNames.MaxTimeInVent
					) __instance.ValidRange = new FloatRange(0f,50f);
					
				if (__instance.Title == StringNames.EscapeTime ||
					__instance.Title == StringNames.FinalEscapeTime
					) __instance.ValidRange = new FloatRange(0f,300f);
				
				__instance.AdjustButtonsActiveState();
			}
		}
		[HarmonyPatch(typeof(ChatController), nameof(ChatController.AddChat))]
		public static class AddChatPatch
		{
			public static void Prefix(PlayerControl sourcePlayer, string chatText)
			{
				if (!AmongUsClient.Instance.AmHost) return;
				if (string.IsNullOrWhiteSpace(chatText)) return;

				string[] args = chatText.Split(
					' ',
					StringSplitOptions.RemoveEmptyEntries
				);

				if (args.Length == 0) return;

				switch (args[0].ToLowerInvariant())
				{
					case ".цвет": case ".ц": case ".colour": case ".color": case ".c":
					case "/цвет": case "/ц": case "/colour": case "/color": case "/c":
						if (args.Length < 2) return;
						if (!LobbyBehaviour.Instance) return;
						if (!ColorHelper.TryGetColor(args[1], out byte colorId)) return;
						if (!AllowColorCommand && sourcePlayer != PlayerControl.LocalPlayer) return;
						if (!AllowColorFortegreen && colorId == 18 && sourcePlayer != PlayerControl.LocalPlayer) return;
						sourcePlayer.RpcSetColor(colorId);
						UnityEngine.Debug.Log($"[MMPuL] {sourcePlayer.Data.PlayerName} новый цвет {colorId}");
						break;

					/* case "/larp":
						if (sourcePlayer != PlayerControl.LocalPlayer) return;
						System.Random random = new System.Random();
						PlayerControl.LocalPlayer.RpcSendChat($"⚠Офигеть ✓ вы ☞ ларп ♼ на ☀ {(int)(Math.Pow(random.NextDouble(), 2) * 1001)}% ★ ЭТО ☂ ПРОСТО ✂ БЕЗУМИЕ!!! 〄");
						break; */
				}
			}
		}
		[HarmonyPatch(typeof(ChatController), nameof(ChatController.SendChat))]
		public static class ChatCommand
		{
			public static bool Prefix(ChatController __instance)
			{
				string text = __instance.freeChatField.textArea.text;
				
				string[] args = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

				if (args.Length == 0) return true;

				switch (args[0].ToLowerInvariant())
				{
					case ".помощь": case ".хелп": case ".help": case "/помощь": case "/хелп": case "/help":
						__instance.freeChatField.textArea.Clear();
						__instance.timeSinceLastMessage = 0f;
						__instance.AddChat(PlayerControl.LocalPlayer, "<size=2.5><#F00>ЭТО СООБЩЕНИЕ ВИДИТЕ ТОЛЬКО ВЫ</size>\n\n<#A63BFF>/help - список всех команд (команда доступна только вам)\n\n/color {цвет} - окрасит вас в выбранный цвет");
						return false;
				}
				return true;
			}
		}
		[HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.BeginCrewmate))]
		public static class BeginCrewmatePatch
		{
			public static void Postfix(IntroCutscene __instance) {IntroGameMode(__instance);}
		}
		[HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.BeginImpostor))]
		public static class BeginImpostorPatch
		{
			public static void Postfix(IntroCutscene __instance) {IntroGameMode(__instance);}
		}
		private static void IntroGameMode(IntroCutscene __instance)
		{
			var color = new Color(1f, 1f, 1f);
			switch (GameModeTab)
			{
				case 2:
					__instance.TeamTitle.text = "Мини-игры";
					color = new Color(1f, 0.4f, 0.4f);
					break;
				
				case 3:
					__instance.TeamTitle.text = "Зомби Режим";
					color = new Color(0f, 0.80f, 0f);
					break;

				case 4:
					__instance.TeamTitle.text = "<size=12>Горячая Картошка</size>";
					color = new Color(1f, 0.65f, 0f);
					break;
				
				case 5:
					__instance.TeamTitle.text = "Заморозки";
					color = new Color(0.65f, 1f, 1f);
					break;

				case 6:
					__instance.TeamTitle.text = "Светофор";
					color = new Color(0f, 1f, 0f);
					break;
				
				case 7:
					__instance.TeamTitle.text = "<size=10>Каждый Сам За Себя</size>";
					color = new Color(0f, 1f, 1f);
					break;
				
				case 8:
					__instance.TeamTitle.text = "<size=10>Копы и Преступники</size>";
					color = new Color(0f, 0f, 1f);
					break;
				
				case 9:
					__instance.TeamTitle.text = "<size=10>Забег На Скорость</size>";
					color = new Color(1f, 0.8f, 0.8f);
					break;
				
				case 10:
					__instance.TeamTitle.text = "Хитман";
					color = new Color(0.5f, 0.5f, 0.5f);
					break;

				default:
					return;
			}
			__instance.TeamTitle.color = color;
			__instance.BackgroundBar.material.SetColor("_Color", color);
			__instance.ImpostorText.text = "github.com/conquerAmongUs/MMPuL";
		}
		
		internal class CustomNetworkHelper
		{
			// Метод создания независимой копии настроек
			public static IGameOptions CreateCloneOptions(IGameOptions options)
			{
				var factory = GameManager.Instance.LogicOptions.gameOptionsFactory;
				
				// Пакуем текущие опции в байты
				// Флаг первоапрельского режима берем из менеджера игры
				byte[] byteArray = factory.ToBytes(options, AprilFoolsMode.IsAprilFoolsModeToggledOn);
				
				// Распаковываем обратно в НОВЫЙ изолированный объект
				return factory.FromBytes(byteArray);
			}

			// Отправка персональных настроек конкретному игроку по его OwnerId (ClientId)
			public static void SendPrivateOptions(IGameOptions options, int targetClientId)
			{
				// Создаем надежный сетевой пакет (Reliable)
				MessageWriter writer = MessageWriter.Get(SendOption.Reliable);
				
				// Находим индекс компонента LogicOptions в игре
				int logicIndex = FindLogicOptionsIndex();
				if (logicIndex == -1) return;

				writer.StartMessage((byte)logicIndex);
				
				// Пакуем измененные настройки и пишем их в пакет
				var factory = GameManager.Instance.LogicOptions.gameOptionsFactory;
				writer.WriteBytesAndSize(factory.ToBytes(options, AprilFoolsMode.IsAprilFoolsModeToggledOn));
				writer.EndMessage();

				// Самая сочная строка: шлем пакет напрямую по NetId компонента GameManager конкретному клиенту!
				SendDataFlag(GameManager.Instance.NetId, writer, targetClientId);
			}

			private static int FindLogicOptionsIndex()
			{
				for (int i = 0; i < GameManager.Instance.LogicComponents.Count; i++)
				{
					var component = GameManager.Instance.LogicComponents[i];
					if (component.GetType() == typeof(LogicOptions))
					{
						return i;
					}
				}
				return -1;
			}
			
			public static void SendDataFlag(uint netId, MessageWriter msg, int targetClientId = -1)
			{
				MessageWriter writer = MessageWriter.Get(SendOption.Reliable);

				if(targetClientId == -1)
				{
					writer.StartMessage(InnerNet.Tags.GameData);
					writer.Write(AmongUsClient.Instance.GameId);
				}
				else
				{
					writer.StartMessage(InnerNet.Tags.GameDataTo);
					writer.Write(AmongUsClient.Instance.GameId);
					writer.WritePacked(targetClientId);
				}

				writer.StartMessage((byte)GameDataTypes.DataFlag);
				writer.WritePacked(netId);
				writer.Write(msg, false);
				writer.EndMessage();

				writer.EndMessage();
				AmongUsClient.Instance.SendOrDisconnect(writer);
				writer.Recycle();
			}
			
			public static void ResetAllPlayersToLobbySettings()
			{
				try
				{
					if (GameManager.Instance == null || GameManager.Instance.LogicOptions == null) return;

					// Берем чистые, оригинальные настройки лобби с хоста
					IGameOptions normalOptions = MultiModePlugin.SavedLobbyOptionsBackup ?? GameManager.Instance?.LogicOptions?.currentGameOptions;

					if (PlayerControl.AllPlayerControls == null) return;

					// Пробегаемся по всем игрокам в комнате
					foreach (var player in PlayerControl.AllPlayerControls)
					{
						if (player == null || player.Data == null) continue;

						// Отправляем каждому игроку оригинальный пакет настроек лобби по его OwnerId
						SendPrivateOptions(normalOptions, player.OwnerId);
					} 
					
					UnityEngine.Debug.Log("[MMPuL] All players successfully reset to original lobby options.");
				}
				catch (Exception e)
				{
					UnityEngine.Debug.Log("[MMPuL] Reset Error: " + e.Message);
				}
			}
		}
    }
	
	public class Coroutines : MonoBehaviour
	{
		public Coroutines(System.IntPtr ptr) : base(ptr) {}
		
		public static Coroutines Instance;

		private void Awake()
		{
			Instance = this;
		}
		
		public void CoVentDesyncFixStart(PlayerControl p, int ventId)
		{
			StartCoroutine(CoVentDesyncFix(p, ventId).WrapToIl2Cpp());
		}
		private IEnumerator CoVentDesyncFix(PlayerControl p, int ventId)
		{
			yield return new WaitForSeconds(1f);
			p.MyPhysics.RpcBootFromVent(ventId);
		}
		public bool IsEndingGame { get; private set; }
		public void CoEndGameStart(bool teamwin = false, MultiModePlugin.GM gm = MultiModePlugin.GM.Classic, float waitsec = 1f, bool discon = false)
		{
			if (IsEndingGame) return;
			IsEndingGame = true;
			StartCoroutine(CoEndGame(teamwin, gm, waitsec, discon).WrapToIl2Cpp());
		}
		private IEnumerator CoEndGame(bool teamwin = false, MultiModePlugin.GM gm = MultiModePlugin.GM.Classic, float waitsec = 1f, bool discon = false)
		{
			yield return new WaitForSeconds(0.2f);
			string impP = "";
			string crwP = "";
			MultiModePlugin.ChatWinText = "";
			if (gm == MultiModePlugin.GM.Zombie)
			{
				var tc = MultiModePlugin.TrackedColors;
				BatchedMessage batch = new BatchedMessage();
				foreach(PlayerControl player in PlayerControl.AllPlayerControls)
				{
					if (player == null || player.Data == null) continue;
					if (!tc.TryGetValue(player.PlayerId, out int colorId))
						continue;
					if (colorId == 2) {
						batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
						impP += $"\t{player.Data.PlayerName}\n";
					}
					else {
						batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
						crwP += $"\t{player.Data.PlayerName}\n";
					}
				}
				batch.FinishBatch();
			}
			if (gm == MultiModePlugin.GM.HotPotato)
			{
				BatchedMessage batch = new BatchedMessage();
				foreach(PlayerControl player in PlayerControl.AllPlayerControls)
				{
					if (player == null || player.Data == null) continue;
					if (player.Data.IsDead) {
						batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
						crwP += $"\t{player.Data.PlayerName}\n";
					}
					else {
						batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
						impP += $"\t{player.Data.PlayerName}\n";
					}
				}
				batch.FinishBatch();
			}
			if (gm == MultiModePlugin.GM.FreezeTag)
			{
				var tc = MultiModePlugin.TrackedColors;
				BatchedMessage batch = new BatchedMessage();
				foreach(PlayerControl player in PlayerControl.AllPlayerControls)
				{
					if (player == null || player.Data == null) continue;
					if (!tc.TryGetValue(player.PlayerId, out int colorId))
						continue;
					if (colorId == 0) {
						batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
						impP += $"\t{player.Data.PlayerName}\n";
					}
					else {
						batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
						crwP += $"\t{player.Data.PlayerName}\n";
					}
				}
				batch.FinishBatch();
			}
			if (gm == MultiModePlugin.GM.Traffic)
			{
				var tc = MultiModePlugin.TrackedColors;
				BatchedMessage batch = new BatchedMessage();
				foreach(PlayerControl player in PlayerControl.AllPlayerControls)
				{
					if (player == null || player.Data == null) continue;
					if (!tc.TryGetValue(player.PlayerId, out int colorId))
						continue;
					if (colorId == 10) {
						batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
						impP += $"\t{player.Data.PlayerName}\n";
					}
					else {
						batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
						crwP += $"\t{player.Data.PlayerName}\n";
					}
				}
				batch.FinishBatch();
			}
			if (gm == MultiModePlugin.GM.FFA)
			{
				BatchedMessage batch = new BatchedMessage();
				foreach (PlayerControl player in PlayerControl.AllPlayerControls)
				{
					if (player == null || player.Data == null) continue;

					bool isWinner = false;
					if (MultiModePlugin.IsTeamFFAActive && MultiModePlugin.WinningTeamId != -1)
					{
						// В Team FFA победители — игроки выигравшей команды
						isWinner = MultiModePlugin.playerTeams.TryGetValue(player.PlayerId, out int tId) && tId == MultiModePlugin.WinningTeamId;
					}
					else
					{
						// В обычном FFA победитель — выживший игрок
						isWinner = !player.Data.IsDead;
					}

					if (isWinner)
					{
						batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
						impP += $"\t{player.Data.PlayerName}{MultiModePlugin.KillsSuffix(player.PlayerId)}\n";
					}
					else
					{
						batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
						crwP += $"\t{player.Data.PlayerName}{MultiModePlugin.KillsSuffix(player.PlayerId)}\n";
					}
				}
				batch.FinishBatch();
				MultiModePlugin.WinningTeamId = -1;
			}
			if (gm == MultiModePlugin.GM.CNR)
			{
				var tc = MultiModePlugin.TrackedColors;
				BatchedMessage batch = new BatchedMessage();
				foreach(PlayerControl player in PlayerControl.AllPlayerControls)
				{
					if (player == null || player.Data == null) continue;
					if (!tc.TryGetValue(player.PlayerId, out int colorId))
						continue;
					if (colorId == 1) {
						batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
						impP += $"\t{player.Data.PlayerName}\n";
					}
					else {
						batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
						crwP += $"\t{player.Data.PlayerName}\n";
					}
				}
				batch.FinishBatch();
			}
			if (gm == MultiModePlugin.GM.RoomRush)
			{
				BatchedMessage batch = new BatchedMessage();
				foreach(PlayerControl player in PlayerControl.AllPlayerControls)
				{
					if (player == null || player.Data == null) continue;
					if (!player.Data.IsDead && ActivePlayers.Contains(player)) {
						batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
						impP += $"\t{player.Data.PlayerName}\n";
					}
					else {
						batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
						crwP += $"\t{player.Data.PlayerName}\n";
					}
				}
				batch.FinishBatch();
			}
			if (gm == MultiModePlugin.GM.Hitman)
			{
				MultiModePlugin.hitmanGameActive = false;
				BatchedMessage batch = new BatchedMessage();
				foreach(PlayerControl player in PlayerControl.AllPlayerControls)
				{
					if (player == null || player.Data == null) continue;
					
					if (!player.Data.IsDead) {
						batch.QueueSetRole(player, RoleTypes.ImpostorGhost, true);
						impP += $"\t{player.Data.PlayerName}{MultiModePlugin.KillsSuffix(player.PlayerId)}\n";
					}
					else {
						batch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
						crwP += $"\t{player.Data.PlayerName}{MultiModePlugin.KillsSuffix(player.PlayerId)}\n";
					}
				}
				batch.FinishBatch();
			}
			MultiModePlugin.BuildChatWinText(impP, crwP, gm, teamwin, discon);
			yield return new WaitForSeconds(waitsec);
			if (!discon)
			{
				if (teamwin)
				{
					UnityEngine.Debug.Log($"[MMPuL] CoEndGame Победа предателей");
					if (GameOptionsManager.Instance.CurrentGameOptions.GameMode == GameModes.HideNSeek) GameManager.Instance.RpcEndGame(GameOverReason.HideAndSeek_ImpostorsByKills, false);
					else GameManager.Instance.RpcEndGame(GameOverReason.ImpostorsByKill, false);
				}
				else
				{
					UnityEngine.Debug.Log($"[MMPuL] CoEndGame Победа мирных");
					if (GameOptionsManager.Instance.CurrentGameOptions.GameMode == GameModes.HideNSeek) GameManager.Instance.RpcEndGame(GameOverReason.HideAndSeek_CrewmatesByTimer, false);
					else GameManager.Instance.RpcEndGame(GameOverReason.CrewmatesByTask, false);
				}
			}
			else
			{
				UnityEngine.Debug.Log($"[MMPuL] CoEndGame Дисконнект");
				GameManager.Instance.RpcEndGame(GameOverReason.ImpostorDisconnect, false);
			}
			IsEndingGame = false;
		}
		
		public void CoChaosModeStart()
		{
			StartCoroutine(CoChaosMode().WrapToIl2Cpp());
		}
		private IEnumerator CoChaosMode()
		{
			// Ждем 10 секунд пока идет сцена с ролями
			yield return new WaitForSeconds(10f);

			// Условие: цикл работает, пока игра идет (Started) И режим Хаос активен
			// GameManager.Instance.GameState — это встроенное состояние игры в Among Us
			while (GameManager.Instance != null && 
				   AmongUsClient.Instance.GameState == AmongUsClient.GameStates.Started && 
				   MultiModePlugin.IsChaosActive)
			{
				// 1. Выбор случайного живого игрока
				var livePlayers = new List<PlayerControl>();
				foreach (var p in GameData.Instance.AllPlayers)
				{
					if (p != null && p.Object != null && !p.IsDead)
					{
						livePlayers.Add(p.Object);
					}
				}

				// 2. Логика Хаоса
				if (livePlayers.Count > 0)
				{
					PlayerControl target = livePlayers[UnityEngine.Random.Range(0, livePlayers.Count)];
					int eventType = UnityEngine.Random.Range(0, 3);
					if (eventType >= 2 && !target.Data.Role.IsImpostor) {eventType = UnityEngine.Random.Range(0, 2);}
					UnityEngine.Debug.Log($"[MMPuL] Для {target.Data.PlayerName} хаос ивент {eventType}");
					switch (eventType)
					{
						case 0:
							float newSpeed = UnityEngine.Random.Range(0.5f, 3.0f);
							ApplyChaosSetting(target, FloatOptionNames.PlayerSpeedMod, newSpeed);
							UnityEngine.Debug.Log($"[MMPuL] {target.Data.PlayerName} новая скорость {newSpeed}");
							break;
						case 1:
							float newVision = UnityEngine.Random.Range(0.35f, 1.5f);
							if (target.Data.Role.IsImpostor) {ApplyChaosSetting(target, FloatOptionNames.ImpostorLightMod, newVision);}
							else {ApplyChaosSetting(target, FloatOptionNames.CrewLightMod, newVision);}
							UnityEngine.Debug.Log($"[MMPuL] {target.Data.PlayerName} новое зрение {newVision}");
							break;
						case 2:
							float newKill = UnityEngine.Random.Range(1f, 25f);
							ApplyChaosSetting(target, FloatOptionNames.KillCooldown, newKill);
							RoleTypes currentRole = target.Data.RoleType;
							target.RpcSetRole(currentRole, true);
							UnityEngine.Debug.Log($"[MMPuL] {target.Data.PlayerName} новая перезарядка убийства {newKill}");
							break;
					}
				}
				
				// Ждем время, настроенное в GUI
				yield return new WaitForSeconds(MultiModePlugin.ChaosInterval);
			}

			// Здесь корутина сама завершается, когда условие while становится false
			MultiModePlugin.IsChaosActive = false; 
			UnityEngine.Debug.Log("[MMPuL] Режим Хаос завершен.");
		}
		private static void ApplyChaosSetting(PlayerControl player, FloatOptionNames optionName, float value)
		{
			// Если это МЫ (Локальный игрок)
			if (player == PlayerControl.LocalPlayer)
			{
				GameManager.Instance.LogicOptions.currentGameOptions.SetFloat(optionName, value);
			}
			// Если это ДРУГОЙ игрок (отправляем пакет)
			else
			{
				IGameOptions privateOptions = MultiModePlugin.CustomNetworkHelper.CreateCloneOptions(GameManager.Instance.LogicOptions.currentGameOptions);
				privateOptions.SetFloat(optionName, value);
				MultiModePlugin.CustomNetworkHelper.SendPrivateOptions(privateOptions, player.OwnerId);
			}
		}
		
		
		public void CoSSPartyStart(PlayerControl target)
		{
			StartCoroutine(CoSSParty(target).WrapToIl2Cpp());
		}
		private IEnumerator CoSSParty(PlayerControl target)
		{
			foreach(PlayerControl player in PlayerControl.AllPlayerControls)
			{
				if (target == null) {target = PlayerControl.AllPlayerControls[UnityEngine.Random.Range(0, PlayerControl.AllPlayerControls.Count)];}
				if (player == null || player.Data == null) continue;
				if (player.shapeshiftTargetPlayerId == player.PlayerId) continue;
				
				BatchedMessage batch = new BatchedMessage();
				RoleTypes currentRole = player.Data.RoleType;
				
				batch.QueueSetRole(player, RoleTypes.Shapeshifter, true);
				if (player.Data.IsDead)
				{
					batch.QueueShapeshift(player, player, false);
					UnityEngine.Debug.Log($"[MMPuL] {player.Data.PlayerName} превращен в себя");
				}
				else
				{
					batch.QueueShapeshift(player, target, false);
					UnityEngine.Debug.Log($"[MMPuL] {player.Data.PlayerName} превращен в {target.Data.PlayerName}");
				}
				
				batch.QueueSetRole(player, currentRole, true);
				
				batch.FinishBatch();
				// This function can send up to 42 reliable messages at once, so we need to implement a delay to avoid getting disconnected
				yield return Effects.Wait(0.05f);
			}
		}
		
		public void CoSSPartySwapStart()
		{
			StartCoroutine(CoSSPartySwap().WrapToIl2Cpp());
		}
		private IEnumerator CoSSPartySwap()
		{
			List<PlayerControl> players = new List<PlayerControl>();

			foreach (PlayerControl p in PlayerControl.AllPlayerControls)
			{
				players.Add(p);
			}

			if (players.Count < 2)
				yield break;

			List<PlayerControl> targets = new List<PlayerControl>();

			foreach (PlayerControl p in players)
			{
				targets.Add(p);
			}

			// Генерируем перестановку, пока никто не попадает в самого себя.
			do
			{
				targets = new List<PlayerControl>(players);

				// Fisher-Yates Shuffle
				for (int i = targets.Count - 1; i > 0; i--)
				{
					int j = UnityEngine.Random.Range(0, i + 1);
					(targets[i], targets[j]) = (targets[j], targets[i]);
				}

			} while (HasSelfTarget(players, targets));
			
			for (int i = 0; i < players.Count; i++)
			{
				PlayerControl player = players[i];
				PlayerControl target = targets[i];
				
				if (player == null || player.Data == null) continue;
				if (target == null || target.Data == null) continue;
				if (player.shapeshiftTargetPlayerId == player.PlayerId) continue;
				BatchedMessage batch = new BatchedMessage();
				RoleTypes currentRole = player.Data.RoleType;

				batch.QueueSetRole(player, RoleTypes.Shapeshifter, true);
				if (player.Data.IsDead)
				{
					batch.QueueShapeshift(player, player, false);
					UnityEngine.Debug.Log($"[MMPuL] {player.Data.PlayerName} превращен в себя");
				}
				else
				{
					batch.QueueShapeshift(player, target, false);
					UnityEngine.Debug.Log($"[MMPuL] {player.Data.PlayerName} превращен в {target.Data.PlayerName}");
				}
				batch.QueueSetRole(player, currentRole, true);

				batch.FinishBatch();
				yield return Effects.Wait(0.05f);
			}
		}
		private bool HasSelfTarget(List<PlayerControl> players, List<PlayerControl> targets)
		{
			for (int i = 0; i < players.Count; i++)
			{
				if (players[i] == targets[i])
					return true;
			}

			return false;
		}
		public void CoSSPartyGhostBackStart()
		{
			StartCoroutine(CoSSPartyGhostBack().WrapToIl2Cpp());
		}
		private IEnumerator CoSSPartyGhostBack()
		{
			foreach(PlayerControl player in PlayerControl.AllPlayerControls)
			{
				if (player == null || player.Data == null) continue;
				if (!player.Data.IsDead) continue;
				if (player.shapeshiftTargetPlayerId == player.PlayerId) continue;
				BatchedMessage batch = new BatchedMessage();
				RoleTypes currentRole = player.Data.RoleType;
				
				batch.QueueSetRole(player, RoleTypes.Shapeshifter, true);
				batch.QueueShapeshift(player, player, false);
				UnityEngine.Debug.Log($"[MMPuL] {player.Data.PlayerName} превращен в себя");
				
				batch.QueueSetRole(player, currentRole, true);
				
				batch.FinishBatch();
				// This function can send up to 42 reliable messages at once, so we need to implement a delay to avoid getting disconnected
				yield return Effects.Wait(0.05f);
			}
		}
		
		public void CoFFAModeStart()
		{
			StartCoroutine(CoFFAMode().WrapToIl2Cpp());
		}
		private IEnumerator CoFFAMode()
		{
			if (MultiModePlugin.IsTeamFFAActive)
			{
				// Собираем и перемешиваем список игроков для случайного распределения по командам
				List<PlayerControl> allPlayers = new List<PlayerControl>();
				foreach (PlayerControl p in PlayerControl.AllPlayerControls)
				{
					if (p != null && p.Data != null && !p.Data.Disconnected)
					{
						allPlayers.Add(p);
					}
				}

				// Перемешивание Фишера — Йетса
				for (int i = allPlayers.Count - 1; i > 0; i--)
				{
					int j = UnityEngine.Random.Range(0, i + 1);
					(allPlayers[i], allPlayers[j]) = (allPlayers[j], allPlayers[i]);
				}

				// Получаем распределение (замените selectedTeamsCount на вашу переменную настроек)
				var (a, b, strTeams, teamDistribution) = MultiModePlugin.GetTeamDistribution(MultiModePlugin.selectedTeamsFFA, allPlayers.Count);
				UnityEngine.Debug.Log($"[MMPuL] Запуск Team FFA. Распределение: {strTeams}");

				// Привязываем каждого игрока к ID его команды
				MultiModePlugin.playerTeams.Clear();
				int currentIndex = 0;

				for (int teamId = 0; teamId < teamDistribution.Length; teamId++)
				{
					int countInTeam = teamDistribution[teamId];
					for (int k = 0; k < countInTeam; k++)
					{
						if (currentIndex < allPlayers.Count)
						{
							MultiModePlugin.playerTeams[allPlayers[currentIndex].PlayerId] = teamId;
							currentIndex++;
						}
					}
				}

				// Отправляем пакеты ролей: союзники видят друг друга предателями, врагов — мирными
				foreach (PlayerControl player in allPlayers)
				{
					int myTeam = MultiModePlugin.playerTeams[player.PlayerId];
					BatchedMessage batch = new BatchedMessage(player.Data.ClientId);

					foreach (PlayerControl target in allPlayers)
					{
						bool isTeammate = MultiModePlugin.playerTeams[target.PlayerId] == myTeam;
						RoleTypes roleToAssign = isTeammate ? RoleTypes.Impostor : RoleTypes.Crewmate;

						batch.QueueSetRole(target, roleToAssign, false);
						UnityEngine.Debug.Log($"[MMPuL] {target.Data.PlayerName} (Команда {MultiModePlugin.playerTeams[target.PlayerId] + 1}) назначен {roleToAssign} для {player.Data.PlayerName}");
					}

					batch.FinishBatch();
					yield return Effects.Wait(0.05f);
				}
			}
			else
			{
				// Классический FFA: каждый видит себя предателем, а других мирными
				foreach (PlayerControl player in PlayerControl.AllPlayerControls)
				{
					BatchedMessage batch = new BatchedMessage(player.Data.ClientId);

					batch.QueueSetRole(player, RoleTypes.Impostor, false);
					UnityEngine.Debug.Log($"[MMPuL] {player.Data.PlayerName} назначен предателем для {player.Data.PlayerName}");

					foreach (PlayerControl p in PlayerControl.AllPlayerControls)
					{
						if (p == player) continue;
						batch.QueueSetRole(p, RoleTypes.Crewmate, false);
						UnityEngine.Debug.Log($"[MMPuL] {p.Data.PlayerName} назначен мирным для {player.Data.PlayerName}");
					}

					batch.FinishBatch();
					yield return Effects.Wait(0.05f);
				}
			}

			// Заставляем сервер думать, что все предатели (работает для обоих режимов)
			BatchedMessage batch1 = new BatchedMessage();
			foreach (PlayerControl player in PlayerControl.AllPlayerControls)
			{
				batch1.QueueSetRole(player, RoleTypes.Impostor, false);
			}
			batch1.FinishBatch();
		}
		
		public void CoClearTaskStart(NetworkedPlayerInfo p)
		{
			StartCoroutine(CoClearTask(p).WrapToIl2Cpp());
		}
		private IEnumerator CoClearTask(NetworkedPlayerInfo p)
		{
			UnityEngine.Debug.Log($"[MMPuL] Ожидание очищения заданий");
			while (HudManager.Instance.IsIntroDisplayed) yield return null;
			if (p == null) yield break;
			
			p.RpcSetTasks(Array.Empty<byte>());
			UnityEngine.Debug.Log($"[MMPuL] Задания очищены для {p.PlayerName}");
		}
		
		public void CoHitmanStart()
		{
			StartCoroutine(CoHitman().WrapToIl2Cpp());
		}
		private IEnumerator CoHitman()
		{
			float matchDuration = MultiModePlugin.hitmanMatchDuration;
			int myMatchId = MultiModePlugin.hitmanMatchId;
			yield return new WaitForSeconds(5f);
			while (HudManager.Instance != null && HudManager.Instance.IsIntroDisplayed) yield return null;
			float startTime = Time.time;
			while (MultiModePlugin.hitmanGameActive)
			{
				// Матч закончился/начался новый — старый таймер должен умереть
				if (myMatchId != MultiModePlugin.hitmanMatchId || ShipStatus.Instance == null || AmongUsClient.Instance.GameState != AmongUsClient.GameStates.Started) yield break;
				if (Time.time - startTime >= matchDuration)
				{
					MultiModePlugin.hitmanGameActive = false;
					CoEndGameStart(true, MultiModePlugin.GM.Hitman, 2f, true);
					yield break;
				}
				/* foreach (var p in PlayerControl.AllPlayerControls)
				{
					if (p.Data.IsDead || p.Data.Disconnected) continue;
					
					if (MultiModePlugin.hitmanTargets.TryGetValue(p.PlayerId, out byte Target))
					{
						BatchedMessage batch = new BatchedMessage(p.Data.ClientId);
						foreach (var p2 in PlayerControl.AllPlayerControls)
						{
							if (p2.Data.IsDead || p2.Data.Disconnected) continue;
							if (p2.PlayerId != Target) batch.QueueProtectPlayer(PlayerControl.LocalPlayer, p2, 10);
						}
						batch.FinishBatch();
					}
				} */
				yield return null;
			}
		}
		// Храним очередь позиций для каждого игрока по его PlayerId
		private static readonly Dictionary<byte, Queue<Vector2>> playerBuffers = new Dictionary<byte, Queue<Vector2>>();

		// Вызывай этот метод при старте игры / появлении игрока
		public void RecordPositionsRoutineStart(PlayerControl player)
		{
			if (player == null) return;
			
			byte id = player.PlayerId;
			if (!playerBuffers.ContainsKey(id))
			{
				playerBuffers[id] = new Queue<Vector2>();
				StartCoroutine(RecordPlayerRoutine(player).WrapToIl2Cpp());
			}
		}

		private IEnumerator RecordPlayerRoutine(PlayerControl player)
		{
			int maxQueueSize = 10; // 0.5 секунд при шаге 0.05 сек (10 * 0.05 = 0.5)
			byte id = player.PlayerId;

			while (GameManager.Instance != null && AmongUsClient.Instance.GameState == AmongUsClient.GameStates.Started)
			{
				if (player != null && !player.Data.IsDead)
				{
					if (!playerBuffers.TryGetValue(id, out var buffer))
					{
						buffer = new Queue<Vector2>();
						playerBuffers[id] = buffer;
					}

					buffer.Enqueue(player.GetTruePosition());

					// Если накопилось больше 10 позиций, убираем самые старые из начала
					if (buffer.Count > maxQueueSize)
					{
						buffer.Dequeue();
					}
				}

				yield return new WaitForSeconds(0.05f);
			}
			
			// Очищаем после окончания игры
			playerBuffers.Remove(id);
		}

		/// <summary>
		/// Возвращает позицию игрока 0.5 секунд назад (точно как твой метод HostPos1SAgo)
		/// </summary>
		public Vector2 GetPosition05SecondsAgo(PlayerControl player)
		{
			if (player == null) return Vector2.zero;

			byte id = player.PlayerId;
			if (playerBuffers.TryGetValue(id, out var buffer) && buffer.Count > 0)
			{
				// Peek() берет самый первый (самый старый) элемент из сохраненных 10 штук
				return buffer.Peek();
			}

			// Если буфер еще пустой (прошло меньше 0.5 сек с начала матча), возвращаем текущую
			return player.GetTruePosition();
		}
		/// <summary>
		/// Проверяет, находился ли игрок в комнате 0.5 секунд назад
		/// </summary>
		public bool WasPlayerInRoom05SecondsAgo(PlayerControl player)
		{
			if (!player) return false;

			// Убедимся, что трекинг запущен (на всякий случай)
			RecordPositionsRoutineStart(player);

			// Получаем прошлую позицию
			Vector2 pastPosition = GetPosition05SecondsAgo(player);

			// Проверяем комнаты по прошлой позиции
			var rooms = RoomsAtPosition(pastPosition);
			if (rooms.Count == 0) return false;

			foreach (var room in rooms)
			{
				if (!room) continue;
				if (room.RoomId is SystemTypes.Hallway) continue;

				if (MultiModePlugin.Hallways.Contains((GameOptionsManager.Instance.CurrentGameOptions.MapId, room.RoomId))) continue;

				return true;
			}

			return false;
		}
		
		private static readonly Dictionary<byte, Dictionary<SystemTypes, byte>> MapRoomTaskIds = new()
		{
			// Skeld (0) & Dleks (3)
			{ 0, new Dictionary<SystemTypes, byte> {
				{ SystemTypes.Admin, 0 }, { SystemTypes.Weapons, 2 }, { SystemTypes.UpperEngine, 3 },
				{ SystemTypes.MedBay, 5 }, { SystemTypes.Storage, 6 }, { SystemTypes.Reactor, 7 },
				{ SystemTypes.LifeSupp, 8 }, { SystemTypes.Cafeteria, 9 }, { SystemTypes.Comms, 10 },
				{ SystemTypes.Electrical, 11 }, { SystemTypes.Nav, 12 }, { SystemTypes.Shields, 18 }
			}},
			{ 3, new Dictionary<SystemTypes, byte> { // Dleks — аналог Skeld
				{ SystemTypes.Admin, 0 }, { SystemTypes.Weapons, 2 }, { SystemTypes.UpperEngine, 3 },
				{ SystemTypes.MedBay, 5 }, { SystemTypes.Storage, 6 }, { SystemTypes.Reactor, 7 },
				{ SystemTypes.LifeSupp, 8 }, { SystemTypes.Cafeteria, 9 }, { SystemTypes.Comms, 10 },
				{ SystemTypes.Electrical, 11 }, { SystemTypes.Nav, 12 }, { SystemTypes.Shields, 18 }
			}},
			// MIRA HQ (1)
			{ 1, new Dictionary<SystemTypes, byte> {
				{ SystemTypes.Admin, 1 }, { SystemTypes.MedBay, 2 }, { SystemTypes.Reactor, 4 },
				{ SystemTypes.Storage, 10 }, { SystemTypes.Greenhouse, 14 }, { SystemTypes.Launchpad, 15 },
				{ SystemTypes.Laboratory, 16 }, { SystemTypes.Cafeteria, 19 }, { SystemTypes.Balcony, 20 },
				{ SystemTypes.Office, 23 }
			}},
			// Polus (2)
			{ 2, new Dictionary<SystemTypes, byte> {
				{ SystemTypes.Dropship, 1 }, { SystemTypes.Weapons, 4 }, { SystemTypes.Electrical, 6 },
				{ SystemTypes.Specimens, 7 }, { SystemTypes.Storage, 10 }, { SystemTypes.BoilerRoom, 13 },
				{ SystemTypes.Comms, 18 }, { SystemTypes.LifeSupp, 24 }
			}},
			// Airship (4)
			{ 4, new Dictionary<SystemTypes, byte> {
				{ SystemTypes.Electrical, 2 }, { SystemTypes.CargoBay, 9 }, { SystemTypes.MainHall, 11 },
				{ SystemTypes.Security, 16 }, { SystemTypes.Lounge, 17 }, { SystemTypes.VaultRoom, 19 },
				{ SystemTypes.Cockpit, 20 }, { SystemTypes.Armory, 21 }, { SystemTypes.Comms, 23 },
				{ SystemTypes.Medical, 24 }, { SystemTypes.ViewingDeck, 25 }, { SystemTypes.Showers, 33 },
				{ SystemTypes.Records, 36 }, { SystemTypes.Kitchen, 40 }
			}},
			// Fungle (5)
			{ 5, new Dictionary<SystemTypes, byte> {
				{ SystemTypes.Lookout, 1 }, { SystemTypes.FishingDock, 4 }, { SystemTypes.Greenhouse, 5 },
				{ SystemTypes.UpperEngine, 6 }, { SystemTypes.MiningPit, 9 }, { SystemTypes.Storage, 11 },
				{ SystemTypes.Laboratory, 13 }, { SystemTypes.Cafeteria, 17 }, { SystemTypes.Comms, 19 },
				{ SystemTypes.SleepingQuarters, 23 }, { SystemTypes.Reactor, 26 }
			}}
		};

		// Вспомогательный метод для определения комнат по координатам точки
		public List<PlainShipRoom> RoomsAtPosition(Vector2 worldPosition)
		{
			var rooms = new List<PlainShipRoom>();
			if (!ShipStatus.Instance) return rooms;

			foreach (var room in ShipStatus.Instance.AllRooms)
			{
				var area = room.roomArea;
				if (!area) continue;

				if (area.OverlapPoint(worldPosition))
				{
					rooms.Add(room);
				}
			}
			return rooms;
		}
		
		public void ClearTaskForRoomRush()
		{
			BatchedMessage batch = new BatchedMessage();
			foreach(PlayerControl player in PlayerControl.AllPlayerControls) {if (!player.Data.IsDead) {batch.QueueSetTasks(player.Data, new byte[] {});}} // голубой
			batch.FinishBatch();
		}
		public void SetTaskForRoomRush(byte[] task)
		{
			BatchedMessage batch = new BatchedMessage();
			foreach(PlayerControl player in PlayerControl.AllPlayerControls) {if (!player.Data.IsDead) {batch.QueueSetTasks(player.Data, task); batch.QueueSetColor(player, 10);}} // голубой
			batch.FinishBatch();
		}
		
		// Список живых игроков
		public List<PlayerControl> ActivePlayers = new List<PlayerControl>();

		// Получаем координаты игрока с учётом локального/удалённого игрока
		private Vector2 GetPlayerPosition(PlayerControl player)
		{
			if (player == PlayerControl.LocalPlayer)
			{
				return MultiModePlugin.HostPos1SAgo(); // Метод для себя
			}
			return player.GetTruePosition(); // Для остальных
		}

		// Проверка, находится ли игрок в целевой комнате
		private bool IsPlayerInTargetRoom(PlayerControl player, SystemTypes targetRoom)
		{
			if (player == null || player.Data == null) return false;
			if (player.inVent || player.onLadder || player.inMovingPlat) return false;
			Vector2 pos = GetPlayerPosition(player);
			List<PlainShipRoom> rooms = RoomsAtPosition(pos);
			foreach (var room in rooms)
			{
				if (room != null && room.RoomId == targetRoom)
				{
					return true;
				}
			}
			return false;
		}
		
		public void CoRoomRushStart()
		{
			StartCoroutine(CoRoomRush().WrapToIl2Cpp());
		}
		private IEnumerator CoRoomRush()
		{
			yield return new WaitForSeconds(5f);
			
			// Ждём завершения интро
			while (HudManager.Instance.IsIntroDisplayed)
				yield return null;
			
			if (AmongUsClient.Instance.GameState != AmongUsClient.GameStates.Started) yield break;
			MultiModePlugin.RoomRushActive = true;
			
			byte mapId = GameManager.Instance.LogicOptions.MapId;

			if (!MapRoomTaskIds.ContainsKey(mapId))
			{
				UnityEngine.Debug.LogError($"[MMPuL] карта {mapId} не поддерживается");
				MultiModePlugin.RoomRushActive = false;
				yield break;
			}

			var availableRooms = MapRoomTaskIds[mapId];

			// Инициализируем список активных (живых) игроков
			ActivePlayers.Clear();
			foreach (var player in PlayerControl.AllPlayerControls)
			{
				if (player != null && player.Data != null && !player.Data.IsDead && !player.Data.Disconnected)
				{
					ActivePlayers.Add(player);
				}
			}

			List<SystemTypes> roomKeys = new List<SystemTypes>(availableRooms.Keys);

			// --- ФИЛЬТРАЦИЯ СТАРТОВОЙ КОМНАТЫ ---
			SystemTypes? forbiddenFirstRoom = null;
			if (mapId == 0 || mapId == 3) forbiddenFirstRoom = SystemTypes.Cafeteria; // Skeld / Dleks
			else if (mapId == 1) forbiddenFirstRoom = SystemTypes.Launchpad; // Mira HQ
			else if (mapId == 2) forbiddenFirstRoom = SystemTypes.Dropship;  // Polus

			// Выбираем первую комнату с учётом запрета
			SystemTypes currentTargetRoom;
			do
			{
				currentTargetRoom = roomKeys[UnityEngine.Random.Range(0, roomKeys.Count)];
			}
			while (forbiddenFirstRoom.HasValue && currentTargetRoom == forbiddenFirstRoom.Value && roomKeys.Count > 1);
			bool firstRound = true;

			while (MultiModePlugin.RoomRushActive && AmongUsClient.Instance.GameState == AmongUsClient.GameStates.Started)
			{
				// 1. Фильтрация отключившихся или умерших игроков
				ActivePlayers.RemoveAll(p => p == null || p.Data == null || p.Data.IsDead || p.Data.Disconnected);

				// Проверка условий окончания игры на старте раунда
				if (ActivePlayers.Count <= 1)
				{
					break;
				}

				// Выбираем новую случайную комнату, отличую от предыдущей (если есть выбор)
				SystemTypes nextRoom = currentTargetRoom;
				if (firstRound)
				{
					firstRound = false; // первая комната уже выбрана с учётом запрета
				}
				else if (roomKeys.Count > 1)
				{
					do
					{
						nextRoom = roomKeys[UnityEngine.Random.Range(0, roomKeys.Count)];
					} while (nextRoom == currentTargetRoom);
				}
				currentTargetRoom = nextRoom;

				byte taskId = availableRooms[currentTargetRoom];

				// Устанавливаем задание всем активным игрокам и красим их в голубой (10)
				ClearTaskForRoomRush();
				yield return new WaitForSeconds(0.25f);
				SetTaskForRoomRush(new byte[] { taskId });

				List<PlayerControl> reachedPlayers = new List<PlayerControl>();
				float timer = MultiModePlugin.RoomRushTimer;
				
				// Рассчитываем, сколько человек могут спастись в этом раунде (все кроме одного!)
				int maxAllowedToSave = ActivePlayers.Count - 1;

				// --- РАУНД ---
				while (timer > 0f && MultiModePlugin.RoomRushActive && AmongUsClient.Instance.GameState == AmongUsClient.GameStates.Started)
				{
					timer -= Time.deltaTime;

					for (int i = ActivePlayers.Count - 1; i >= 0; i--)
					{
						var player = ActivePlayers[i];

						if (player == null || player.Data == null || player.Data.IsDead || player.Data.Disconnected)
						{
							reachedPlayers.Remove(player);
							ActivePlayers.RemoveAt(i);
							continue;
						}

						bool isInRoom = IsPlayerInTargetRoom(player, currentTargetRoom);
						bool isAlreadySaved = reachedPlayers.Contains(player);

						// --- 1. ИГРОК ВОШЁЛ В КОМНАТУ ---
						if (isInRoom && !isAlreadySaved)
						{
							// Проверяем, есть ли ещё свободные места
							if (reachedPlayers.Count < maxAllowedToSave)
							{
								reachedPlayers.Add(player);
								player.RpcSetColor(11);
							}
						}
						// --- 2. ИГРОК ВЫШЕЛ ИЗ КОМНАТЫ ---
						else if (!isInRoom && isAlreadySaved)
						{
							reachedPlayers.Remove(player);
							player.RpcSetColor(10);
						}
					}

					if (ActivePlayers.Count <= 1)
					{
						break;
					}

					// Раунд завершается досрочно ТОЛЬКО если все спасительные места заняты И все эти игроки прямо сейчас стоят в комнате
					maxAllowedToSave = ActivePlayers.Count - 1;
					if (reachedPlayers.Count >= maxAllowedToSave && maxAllowedToSave > 0)
					{
						yield return new WaitForSeconds(0.25f);
						timer -= 0.25f;
						
						// Финальная перепроверка: реально проверяем позиции заново
						bool allStillInRoom = reachedPlayers.Count >= maxAllowedToSave;
						foreach (var rp in reachedPlayers)
						{
							if (!IsPlayerInTargetRoom(rp, currentTargetRoom)) { allStillInRoom = false; break; }
						}
						if (allStillInRoom)
						{
							break;
						}
					}

					yield return null;
				}
				
				if (ActivePlayers.Count <= 1)
				{
					break;
				}
				// --- ИТОГИ РАУНДА ---

				// Игроки, которые НЕ успели добежать вовремя
				List<PlayerControl> failedPlayers = new List<PlayerControl>();
				foreach (var player in ActivePlayers)
				{
					if (!reachedPlayers.Contains(player))
					{
						failedPlayers.Add(player);
					}
				}

				// Обработка опоздавших (смерть)
				if (failedPlayers.Count > 0)
				{
					BatchedMessage deathBatch = new BatchedMessage();
					foreach (var player in failedPlayers)
					{
						// Превращаем игрока в призрака / убиваем
						deathBatch.QueueSetRole(player, RoleTypes.CrewmateGhost, true);
						ActivePlayers.Remove(player);
					}
					deathBatch.FinishBatch();
				}

				// Небольшая пауза между раундами
				yield return new WaitForSeconds(0.75f);
			}

			// --- ФИНАЛ ИГРЫ ---
			MultiModePlugin.RoomRushActive = false;

			// Очищаем от умерших перед подсчётом победы
			ActivePlayers.RemoveAll(p => p == null || p.Data == null || p.Data.IsDead || p.Data.Disconnected);

			if (AmongUsClient.Instance.GameState != AmongUsClient.GameStates.Started) yield break;

			if (ActivePlayers.Count == 1) UnityEngine.Debug.Log($"[MMPuL] Победитель: {ActivePlayers[0].Data.PlayerName}");
			else UnityEngine.Debug.Log("[MMPuL] Никто не выжил.");
			Coroutines.Instance.CoEndGameStart(true, MultiModePlugin.GM.RoomRush);
		}
	
		// я точно не спиздил это из EHR
		public void RpcVersion()
		{
			StartCoroutine(Version().WrapToIl2Cpp());
		}
		private IEnumerator Version()
		{
			UnityEngine.Debug.Log("[MMPuL] RpcVersion");
			yield return null;
			while (PlayerControl.LocalPlayer == null) yield return null;
			
			var version = MultiModePlugin.PackVersion(MultiModePlugin.mmpulverHueLast, MultiModePlugin.mmpulverX, MultiModePlugin.mmpulverY, MultiModePlugin.mmpulverZ);
			
			MessageWriter writer = AmongUsClient.Instance.StartRpcImmediately(PlayerControl.LocalPlayer.NetId, 111, SendOption.Reliable);
			writer.Write(version);
			AmongUsClient.Instance.FinishRpcImmediately(writer);
			
			MultiModePlugin.playerVersions.TryAdd(PlayerControl.LocalPlayer.PlayerId, version);
		}
		
		public void RpcGM()
		{
			StartCoroutine(GM().WrapToIl2Cpp());
		}
		private IEnumerator GM()
		{
			UnityEngine.Debug.Log("[MMPuL] RpcGM");
			if (PlayerControl.LocalPlayer == null) yield break;
			
			MessageWriter writer = AmongUsClient.Instance.StartRpcImmediately(PlayerControl.LocalPlayer.NetId, 112, SendOption.Reliable);
			writer.Write(MultiModePlugin.GameModeTab);
			AmongUsClient.Instance.FinishRpcImmediately(writer);
		}
	}
	public class BatchedMessage
	{
		public MessageWriter writer;
		public readonly int targetClientId;
		public bool skipLocalHandling = false;
		public BatchedMessage(int targetClientId = -1)
		{
			writer = MessageWriter.Get(SendOption.Reliable);
			this.targetClientId = targetClientId;
			if(targetClientId == -1)
			{
				writer.StartMessage(InnerNet.Tags.GameData);
				writer.Write(AmongUsClient.Instance.GameId);
			}
			else
			{
				writer.StartMessage(InnerNet.Tags.GameDataTo);
				writer.Write(AmongUsClient.Instance.GameId);
				writer.WritePacked(targetClientId);
			}
		}
		private bool IsGlobal
		{
			get { return !skipLocalHandling && targetClientId == (int)-1; }
		}

		private bool AmTarget
		{
			get { return !skipLocalHandling && targetClientId == AmongUsClient.Instance.ClientId; }
		}

		public void QueueSetRole(PlayerControl source, RoleTypes role, bool canOverride = false)
		{
			if(IsGlobal || AmTarget)
			{
				source.StartCoroutine(source.CoSetRole(role, canOverride));
				if(AmTarget) return;
			}

			writer.StartMessage((byte)GameDataTypes.RpcFlag);
			writer.WritePacked(source.NetId);
			writer.Write((byte)RpcCalls.SetRole);
			writer.Write((ushort)role);
			writer.Write(canOverride);
			writer.EndMessage();
		}

		public void QueueShapeshift(PlayerControl source, PlayerControl target, bool shouldAnimate)
		{
			source.Shapeshift(target, shouldAnimate);

			writer.StartMessage((byte)GameDataTypes.RpcFlag);
			writer.WritePacked(source.NetId);
			writer.Write((byte)RpcCalls.Shapeshift);
			writer.WriteNetObject(target);
			writer.Write(shouldAnimate);
			writer.EndMessage();
		}
		
		public void QueueSetTasks(NetworkedPlayerInfo player, byte[] tasks)
		{
			player.SetTasks(tasks);
			writer.StartMessage((byte)GameDataTypes.RpcFlag);
			writer.WritePacked(player.NetId);
			writer.Write((byte)RpcCalls.SetTasks);
			writer.WriteBytesAndSize(tasks);
			writer.EndMessage();
		}
		
		public void QueueSetColor(PlayerControl source, byte color)
		{
			if(IsGlobal || AmTarget)
			{
				source.SetColor(color);
				if(AmTarget) return;
			}
			
			writer.StartMessage((byte)GameDataTypes.RpcFlag);
			writer.WritePacked(source.NetId);
			writer.Write((byte)RpcCalls.SetColor);
			writer.Write(source.Data.NetId);
			writer.Write(color);
			writer.EndMessage();
		}
		
		public void QueueSendChat(PlayerControl source, string text)
		{
			HudManager.Instance.Chat.AddChat(source, text, false);
			writer.StartMessage((byte)GameDataTypes.RpcFlag);
			writer.WritePacked(source.NetId);
			writer.Write((byte)RpcCalls.SendChat);
			writer.Write(text);
			writer.EndMessage();
		}
		
		public void FinishBatch()
		{
			writer.EndMessage();
			AmongUsClient.Instance.SendOrDisconnect(writer);
			writer.Recycle();
		}
	}
	
	public record ColorInfo(byte Id, params string[] Aliases);
	public static class ColorHelper
	{
		public static readonly ColorInfo[] Colors =
		{
			new(0, "0", "red", "красн", "красный", "помидор"),
			new(1, "1", "blue", "син", "синий"),
			new(2, "2", "green", "зел", "зеленый", "зелёный"),
			new(3, "3", "pink", "роз", "розовый", "шлюха"),
			new(4, "4", "orange", "оранж", "оранжевый", "трамп"),
			new(5, "5", "yellow", "желт", "жёлт", "желтый", "жёлтый"),
			new(6, "6", "black", "черн", "чёрн", "черный", "чёрный"),
			new(7, "7", "white", "бел", "белый"),
			new(8, "8", "purple", "фиол", "фиолет", "фиолетовый"),
			new(9, "9", "brown", "корич", "коричн", "коричневый", "говно", "какашка"),
			new(10, "10", "cyan", "голуб", "голубой", "бирюзовый", "гей"),
			new(11, "11", "lime", "лайм", "лаймовый", "салат", "салатовый"),
			new(12, "12", "maroon", "бордо", "бордовый", "борода"),
			new(13, "13", "rose", "сирень", "сиреневый"),
			new(14, "14", "banana", "банан", "банановый"),
			new(15, "15", "gray", "сер", "серый"),
			new(16, "16", "tan", "беж", "бежевый"),
			new(17, "17", "coral", "корал", "коралл", "кораловый", "коралловый"),
			new(18, "18", "fortegreen", "forte", "форте", "фортегрин", "???"),
		};

		private static readonly Dictionary<string, byte> AliasMap =
			Colors
				.SelectMany(c => c.Aliases.Select(alias => new KeyValuePair<string, byte>(alias, c.Id)))
				.ToDictionary(x => x.Key, x => x.Value, StringComparer.OrdinalIgnoreCase);

		public static bool TryGetColor(string input, out byte colorId)
		{
			return AliasMap.TryGetValue(input.Trim(), out colorId);
		}
	}

	public static class MMPuLConfig
	{
		private static readonly Dictionary<string, string> Data =
			new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		private static readonly object LockObject = new object();

		public static string FolderPath { get; private set; }
		public static string FilePath { get; private set; }

		// Инициализация и загрузка файла
		public static void Load()
		{
			lock (LockObject)
			{
				string modDirectory = Path.GetDirectoryName(
					Assembly.GetExecutingAssembly().Location
				);

				FolderPath = Path.GetFullPath(
					Path.Combine(modDirectory, "..", "config", "MMPuL")
				);

				FilePath = Path.Combine(FolderPath, "MMPuL.txt");

				if (!Directory.Exists(FolderPath))
					Directory.CreateDirectory(FolderPath);

				if (!File.Exists(FilePath))
					File.WriteAllText(FilePath, "", Encoding.UTF8);

				Data.Clear();

				string content = File.ReadAllText(FilePath, Encoding.UTF8);

				foreach (string entry in SplitEntries(content))
				{
					int separator = FindSeparator(entry);

					if (separator < 0)
						continue;

					string key = entry.Substring(0, separator).Trim();
					string value = entry.Substring(separator + 1).Trim();

					if (key.Length == 0)
						continue;

					Data[key] = value;
				}
			}
		}

		// Получение bool
		public static bool GetBool(string key, bool defaultValue = false)
		{
			lock (LockObject)
			{
				if (!Data.TryGetValue(key, out string value))
					return defaultValue;

				if (bool.TryParse(value, out bool result))
					return result;

				return defaultValue;
			}
		}

		// Получение int
		public static int GetInt(string key, int defaultValue = 0)
		{
			lock (LockObject)
			{
				if (!Data.TryGetValue(key, out string value))
					return defaultValue;

				if (int.TryParse(value, NumberStyles.Integer,
					CultureInfo.InvariantCulture, out int result))
					return result;

				return defaultValue;
			}
		}

		// Получение float
		public static float GetFloat(string key, float defaultValue = 0f)
		{
			lock (LockObject)
			{
				if (!Data.TryGetValue(key, out string value))
					return defaultValue;

				if (float.TryParse(value, NumberStyles.Float,
					CultureInfo.InvariantCulture, out float result))
					return result;

				return defaultValue;
			}
		}

		// Получение string
		public static string GetString(string key, string defaultValue = "")
		{
			lock (LockObject)
			{
				if (!Data.TryGetValue(key, out string value))
					return defaultValue;

				return DecodeString(value);
			}
		}

		// Установка значений
		public static void SetBool(string key, bool value)
		{
			SetValue(key, value.ToString().ToLowerInvariant());
		}

		public static void SetInt(string key, int value)
		{
			SetValue(key, value.ToString(CultureInfo.InvariantCulture));
		}

		public static void SetFloat(string key, float value)
		{
			SetValue(key, value.ToString("R", CultureInfo.InvariantCulture));
		}

		public static void SetString(string key, string value)
		{
			SetValue(key, EncodeString(value ?? ""));
		}

		// Удаление настройки
		public static void Remove(string key)
		{
			lock (LockObject)
			{
				Data.Remove(key);
			}
		}

		// Сохранение всех значений в файл
		public static void Save()
		{
			lock (LockObject)
			{
				StringBuilder builder = new StringBuilder();

				foreach (var pair in Data)
				{
					builder.Append(pair.Key);
					builder.Append('=');
					builder.Append(pair.Value);
					builder.Append(';');
					builder.AppendLine();
				}

				File.WriteAllText(FilePath, builder.ToString(), Encoding.UTF8);
			}
		}

		private static void SetValue(string key, string value)
		{
			if (string.IsNullOrWhiteSpace(key))
				throw new ArgumentException("Config key cannot be empty.");

			lock (LockObject)
			{
				Data[key] = value;
			}
		}

		// Кодирование строк в кавычки
		private static string EncodeString(string value)
		{
			return "\"" + value
				.Replace("\\", "\\\\")
				.Replace("\"", "\\\"")
				.Replace(";", "\\;")
				.Replace("=", "\\=") + "\"";
		}

		private static string DecodeString(string value)
		{
			if (value.Length < 2 || value[0] != '"' ||
				value[value.Length - 1] != '"')
				return value;

			StringBuilder result = new StringBuilder();
			bool escaped = false;

			for (int i = 1; i < value.Length - 1; i++)
			{
				char c = value[i];

				if (escaped)
				{
					result.Append(c);
					escaped = false;
				}
				else if (c == '\\')
				{
					escaped = true;
				}
				else
				{
					result.Append(c);
				}
			}

			if (escaped)
				result.Append('\\');

			return result.ToString();
		}

		// Разделение записей по ; вне кавычек
		private static List<string> SplitEntries(string content)
		{
			List<string> entries = new List<string>();
			StringBuilder current = new StringBuilder();

			bool inQuotes = false;
			bool escaped = false;

			foreach (char c in content)
			{
				if (escaped)
				{
					current.Append(c);
					escaped = false;
					continue;
				}

				if (c == '\\')
				{
					current.Append(c);
					escaped = true;
					continue;
				}

				if (c == '"')
					inQuotes = !inQuotes;

				if (c == ';' && !inQuotes)
				{
					entries.Add(current.ToString());
					current.Clear();
				}
				else
				{
					current.Append(c);
				}
			}

			if (current.Length > 0)
				entries.Add(current.ToString());

			return entries;
		}

		// Поиск первого = вне кавычек
		private static int FindSeparator(string entry)
		{
			bool inQuotes = false;
			bool escaped = false;

			for (int i = 0; i < entry.Length; i++)
			{
				char c = entry[i];

				if (escaped)
				{
					escaped = false;
					continue;
				}

				if (c == '\\')
				{
					escaped = true;
					continue;
				}

				if (c == '"')
					inQuotes = !inQuotes;

				if (c == '=' && !inQuotes)
					return i;
			}

			return -1;
		}
	}

}