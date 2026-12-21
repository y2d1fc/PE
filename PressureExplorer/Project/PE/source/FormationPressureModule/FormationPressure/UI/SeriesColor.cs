using System;
using System.Drawing;
using System.Configuration;
using RWeb6.BO.FormationPressure.GraphView;
using System.ComponentModel;
using System.IO;
using RWeb6.FW.Administration;

namespace RWeb6.FormationPressure.UI
{
    public static class SeriesColor
    {
        #region Variables

        private static readonly PlotSeriesColor[] seriesColors = (PlotSeriesColor[])Enum.GetValues(typeof(PlotSeriesColor));
        //private static readonly KnownColor[] totalColors = (KnownColor[])Enum.GetValues(typeof(KnownColor));
        private static readonly Color[] excludedColors = {Color.White, Color.Gray, Color.DimGray, Color.LightBlue, Color.Lime, 
                                                          Color.LimeGreen, Color.MediumSeaGreen, Color.NavajoWhite, Color.SlateGray, Color.Transparent, Color.Wheat,
                                                          Color.WhiteSmoke, Color.Yellow};
        private static int currentColorIndex;

        private static ExeConfigurationFileMap fileMap;
        private static Configuration config;

        #endregion

        #region Constants

        private const string AppSettingsSectionName = "appSettings";

        #endregion

        #region Private static methods

        private static void getConfig()
        {
            fileMap = new ExeConfigurationFileMap();
            //fileMap.ExeConfigFilename = System.Windows.Forms.Application.StartupPath + "\\SeriesColor.Config";
            //config = ConfigurationManager.OpenMappedExeConfiguration(fileMap, ConfigurationUserLevel.None);
            
            //ARS-20130428
            //locate SeriesColor.config file to all user's application data folder
            string commonAppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            commonAppDataPath = Path.Combine(commonAppDataPath, System.Windows.Forms.Application.CompanyName);
            commonAppDataPath = Path.Combine(commonAppDataPath, System.Windows.Forms.Application.ProductName);
            commonAppDataPath = Path.Combine(commonAppDataPath, "SeriesColor.config");
            fileMap.ExeConfigFilename = commonAppDataPath;
            config = ConfigurationManager.OpenMappedExeConfiguration(fileMap, ConfigurationUserLevel.None);
        }

        #endregion

        #region Public static methods

        public static Color GetColor(Guid wirelineID)
        {
            getConfig();
            string runSeriesColor = wirelineID.ToString();
            if (config.AppSettings.Settings[runSeriesColor] == null)
            {
                if (currentColorIndex >= seriesColors.Length - 1)
                    currentColorIndex = 0;

                currentColorIndex++;
                while (isColorInUsed(Color.FromName(seriesColors[currentColorIndex].ToString())) || isColorExcluded(Color.FromName(seriesColors[currentColorIndex].ToString())))
                {
                    //ARS-20120302 -- guard so currentColorIndex do not exceed seriesColors.Length
                    //without these lines of code, when the registered series already used all defined color
                    //it will error out of bound, because currentColorIndex exceeds seriesColors.Length
                    if (currentColorIndex >= seriesColors.Length - 1)
                    {
                        currentColorIndex = 0;
                        Random rnd = new Random();
                        currentColorIndex = rnd.Next(1, seriesColors.Length - 1);
                        break;   
                    }
                    //end of ARS-20120302

                    currentColorIndex++;        
                }

                Color color = Color.FromName(seriesColors[currentColorIndex].ToString());
                SaveColor(wirelineID, color);
            }

            int output;
            if (int.TryParse(config.AppSettings.Settings[runSeriesColor].Value, out output))
                return PressureChart.ConvertToChartColor(output);
            return Color.FromName(config.AppSettings.Settings[runSeriesColor].Value);
        }

        public static void SaveColor(Guid wirelineID, Color color)
        {
            getConfig();
            string runSeriesColor = wirelineID.ToString();
            if (config.AppSettings.Settings[runSeriesColor] != null)
            {                
                config.AppSettings.Settings[runSeriesColor].Value = TypeDescriptor.GetConverter(color).ConvertToString(color);
            }
            else
            {
                config.AppSettings.Settings.Add(runSeriesColor, TypeDescriptor.GetConverter(color).ConvertToString(color));
            }

            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection(AppSettingsSectionName);
        }

        public static void DeleteRunColor(Guid wirelineID)
        {
            getConfig();
            string runSeriesColor = wirelineID.ToString();
            if (config.AppSettings.Settings[runSeriesColor] != null)
            {
                config.AppSettings.Settings.Remove(runSeriesColor);
            }

            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection(AppSettingsSectionName);
        }    

        #endregion

        #region Private methods

        private static bool isColorInUsed(Color color)
        {
            getConfig();
            string colorName = TypeDescriptor.GetConverter(color).ConvertToString(color);
            string[] keys = config.AppSettings.Settings.AllKeys;

            if (keys.Length >= seriesColors.Length - 2) // if all colors used by all runs, allow use same color
            {
                //currentColorIndex = 0;
                return false;
            }

            for (int i = 0; i < keys.Length; i++)
            {
                if (config.AppSettings.Settings[keys[i]].Value.ToUpper() == colorName.ToUpper())
                    return true;
            }

            return false;
        }

        private static bool isColorExcluded(Color color)
        {
            getConfig();                        
            for (int i = 0; i < excludedColors.Length; i++)
            {
                if (excludedColors[i] == color)
                    return true;
            }

            return false;
        }

        #endregion
    }
}