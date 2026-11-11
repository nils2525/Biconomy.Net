namespace Biconomy.Net.Objects
{
    /// <summary>
    /// Biconomy API addresses.
    /// </summary>
    public class BiconomyApiAddresses
    {
        #region Properties
        /// <summary>
        /// REST API base address.
        /// </summary>
        public string RestClientAddress { get; set; } = string.Empty;

        /// <summary>
        /// WebSocket API base address.
        /// </summary>
        public string SocketClientAddress { get; set; } = string.Empty;

        /// <summary>
        /// Default Biconomy API addresses.
        /// </summary>
        public static BiconomyApiAddresses Default { get; } = new()
        {
            RestClientAddress = "https://api.biconomy.com",
            // The public web client at https://www.biconomy.com/exchange/BTC_USDT uses this host.
            // Anonymous trade/state subscriptions were verified on 2026-11-11; the documented bei host returns 502.
            SocketClientAddress = "wss://openapi.biconomy.com/ws"
        };
        #endregion
    }
}
