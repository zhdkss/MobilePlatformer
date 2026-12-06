using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum Lang { Kazakh, Russian, English }

// Все тексты игры на трёх языках в одной таблице. Ключ = английская строка.
// Вызовы из скриптов: Loc.Get("LOCKED"), Loc.Get("LEVEL {0}", 2)
public static class Loc
{
    static readonly string[] Codes = { "kk", "ru", "en" };
    static readonly string[] ButtonNames = { "ҚАЗ", "РУС", "ENG" };

    // порядок в массиве: казахский, русский, английский
    static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
    {
        { "PLAY",                new[] { "ОЙНАУ",                   "ИГРАТЬ",             "PLAY" } },
        { "QUIT",                new[] { "ШЫҒУ",                    "ВЫХОД",              "QUIT" } },
        { "LEVELS",              new[] { "ДЕҢГЕЙЛЕР",               "УРОВНИ",             "LEVELS" } },
        { "BACK",                new[] { "АРТҚА",                   "НАЗАД",              "BACK" } },
        { "RESET",               new[] { "ТАЗАЛАУ",                 "СБРОС",              "RESET" } },
        { "MUSIC",               new[] { "МУЗЫКА",                  "МУЗЫКА",             "MUSIC" } },
        { "SOUND FX",            new[] { "ДЫБЫСТАР",                "ЗВУКИ",              "SOUND FX" } },
        { "RESET ALL PROGRESS?", new[] { "ПРОГРЕСТІ ӨШІРУ КЕРЕК ПЕ?", "СБРОСИТЬ ПРОГРЕСС?", "RESET ALL PROGRESS?" } },
        { "YES",                 new[] { "ИӘ",                      "ДА",                 "YES" } },
        { "NO",                  new[] { "ЖОҚ",                     "НЕТ",                "NO" } },
        { "RESUME",              new[] { "ЖАЛҒАСТЫРУ",              "ПРОДОЛЖИТЬ",         "RESUME" } },
        { "RESTART GAME",        new[] { "ҚАЙТА БАСТАУ",            "НАЧАТЬ ЗАНОВО",      "RESTART GAME" } },
        { "BACK TO MENU",        new[] { "МӘЗІРГЕ",                 "В МЕНЮ",             "BACK TO MENU" } },
        { "MENU",                new[] { "МӘЗІР",                   "МЕНЮ",               "MENU" } },
        { "YOU WIN!",            new[] { "СІЗ ЖЕҢДІҢІЗ!",           "ПОБЕДА!",            "YOU WIN!" } },
        { "FX ON",               new[] { "FX ҚОС",                  "FX ВКЛ",             "FX ON" } },
        { "FX OFF",              new[] { "FX ӨШІР",                 "FX ВЫКЛ",            "FX OFF" } },
        { "WATCH AD: +1 HEART",  new[] { "ЖАРНАМА: +1 ЖҮРЕК",       "РЕКЛАМА: +1 СЕРДЦЕ", "WATCH AD: +1 HEART" } },
        { "PRIVACY POLICY",      new[] { "ҚҰПИЯЛЫЛЫҚ САЯСАТЫ",      "КОНФИДЕНЦИАЛЬНОСТЬ", "PRIVACY POLICY" } },
        { "LOCKED",              new[] { "ЖАБЫҚ",                   "ЗАКРЫТО",            "LOCKED" } },
        { "LEVEL {0}",           new[] { "{0}-ДЕҢГЕЙ",              "УРОВЕНЬ {0}",        "LEVEL {0}" } },
        { "BEST SCORE: {0}",     new[] { "РЕКОРД: {0}",             "РЕКОРД: {0}",        "BEST SCORE: {0}" } },
        { "NEED {0} GEMS",       new[] { "ТАҒЫ {0} ТАС КЕРЕК",      "НУЖНО КАМНЕЙ: {0}",  "NEED {0} GEMS" } },
    };

    public static event Action Changed;

    // Язык из сохранения; при первом запуске берём язык телефона
    public static Lang Current
    {
        get
        {
            int i = Array.IndexOf(Codes, SaveSystem.Data.language);
            if (i >= 0) return (Lang)i;
            return Application.systemLanguage == SystemLanguage.Russian ? Lang.Russian : Lang.English;
        }
    }

    public static string Code => Codes[(int)Current];

    public static string ButtonName => ButtonNames[(int)Current];

    public static bool Has(string key) => Table.ContainsKey(key);

    public static string Get(string key)
    {
        return Table.TryGetValue(key, out string[] row) ? row[(int)Current] : key;
    }

    public static string Get(string key, int number) => string.Format(Get(key), number);

    // қаз -> рус -> eng -> қаз
    public static void Next()
    {
        SaveSystem.SetLanguage(Codes[((int)Current + 1) % Codes.Length]);
        Changed?.Invoke();
    }

    // Переводы разной длины: текст сам уменьшается, чтобы не вылезать из кнопки.
    // Шрифту разрешаем несколько атласов: латиница, кириллица и казахские буквы не помещаются в один.
    public static void Fit(TMP_Text label)
    {
        if (label.font != null) label.font.isMultiAtlasTexturesEnabled = true;
        if (label.enableAutoSizing) return;
        float size = label.fontSize;
        label.fontSizeMax = size;
        label.fontSizeMin = size * 0.4f;
        label.enableAutoSizing = true;
        label.textWrappingMode = TextWrappingModes.NoWrap;
    }
}
