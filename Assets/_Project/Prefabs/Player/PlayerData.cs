public static class PlayerData
{
    // HPの管理（初期値は3）
    public static int maxHp = 3;
    public static int currentHp = 3;

    // アイテムの保持判定（ハッカソンなら、個別でbool型を作るのが一番シンプルです）
    public static bool hasSword = false; // 剣を持っているか
    public static bool hasKey = false;   // 鍵を持っているか
    public static bool hasDKey = false;  // 「Dの部屋」の鍵など
}