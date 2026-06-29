using System;

namespace TDMPW_3P_EJ03.Helpers;

public class DataBaseConstants
{
    public const string DataBaseFileName = "TodoSQLite.db3";

    public static string DataBasePath =>
        Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData), DataBaseFileName);

}
