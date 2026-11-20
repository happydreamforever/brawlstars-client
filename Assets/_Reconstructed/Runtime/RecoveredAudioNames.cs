// Exact AudioConfig pathId -> clip-name fallback table recovered from shipped bundle.
public static class RecoveredAudioNames
{
    public static string SoundName(int id)
    {
        switch(id)
        {
            case 0: return "button_click";
            case 1: return "open";
            case 2: return "get_character";
            case 3: return "box_drop";
            case 4: return "get_coin";
            case 5: return "get_gems";
            case 6: return "Get_powerpoints";
            case 7: return "Get_powerpoints";
            case 8: return "get_star_points_01";
            case 9: return "sfx_tap_meta_star_explode_01";
            case 10: return "sfx_tap_meta_star_no_upgrade_01";
            case 11: return "sfx_tap_meta_star_upgrade_01";
            case 12: return "brawl_intro_01";
            case 13: return "brawl_go_01";
            case 14: return "brawl_button_01";
            case 15: return "post_match_win_cheer_01";
            case 16: return "post_match_lose_cheer_01";
            case 17: return "rose_rocket_explo_01";
            case 18: return "pickup_spawn_03";
            case 19: return "countdown_01";
            case 20: return "announcer_vo_goal_01";
            case 21: return "cd_tap_ultra_01";
            case 22: return "cd_rare_01";
            case 23: return "cd_super_rare_01";
            case 24: return "cd_epic_01";
            case 25: return "cd_mythic_01";
            case 26: return "cd_legendary_01";
            case 27: return "cd_ultra_01";
            case 28: return "cd_rare_vo_01";
            case 29: return "cd_super_rare_vo_01";
            case 30: return "cd_epic_vo_01";
            case 31: return "cd_mythic_vo_01";
            case 32: return "cd_legendary_vo_01";
            case 33: return "cd_ultra_vo_01";
            case 34: return "cd_2_vo_01";
            case 35: return "cd_4_vo_01";
            case 36: return "cd_8_vo_01";
            case 37: return "vault_key_get_01";
            case 38: return "maisie_ulti_01";
            case 39: return "jackie_ulti_vo_01";
            default: return string.Empty;
        }
    }
    public static string MusicName(int id)
    {
        switch(id)
        {
            case 0: return "windstock_menu_music_0102";
            case 1: return "brawl_battle";
            default: return string.Empty;
        }
    }
}
