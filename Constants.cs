// Constants.cs

namespace TradingAlgorithms {
    public static class Constants {
        // PUMP_DETECTOR_V3
        public static class PumpDetector {
            // Moving Averages
            public const int FastMAPeriod = 5;
            public const int SlowMAPeriodMin = 21;
            public const int SlowMAPeriodMax = 22;

            // RSI
            public const int RSIPeriod = 14;

            // Volume
            public const int VolumeLookback = 20;

            // Thresholds
            public const double PumpThreshold = 0.05; // Example threshold
            public const double VolumeThreshold = 1.5; // Example threshold
        }

        // SETUP_HUNTER_V3
        public static class SetupHunter {
            // ATR
            public const int ATRPeriod = 14;

            // Candlestick Patterns
            public const string BullishEngulfing = "Bullish Engulfing";
            public const string BearishEngulfing = "Bearish Engulfing";

            // Risk Management
            public const double RiskManagementThreshold = 0.01; // Example threshold

            // Timeframes
            public static readonly string[] Timeframes = { "1m", "5m", "15m", "1h", "1d" };

            // Targets and Stops
            public const double TargetMultiplier = 1.5; // Example multiplier
            public const double StopLossPercentage = 0.02; // Example loss percentage
        }

        // Optimizations for TRY pair on Binance
        public static class TryPairOptimization {
            // Moving Averages
            public const int FastMAPeriod_Try = 5;
            public const int SlowMAPeriodMin_Try = 21;
            public const int SlowMAPeriodMax_Try = 22;

            // RSI
            public const int RSIPeriod_Try = 14;

            // ATR
            public const int ATRPeriod_Try = 14;

            // Volume
            public const int VolumeLookback_Try = 20;

            // Example thresholds for TRY pair
            public const double PumpThreshold_Try = 0.05;
            public const double VolumeThreshold_Try = 1.5;
        }
    }
}