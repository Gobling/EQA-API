using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EqaApi.Models.Eqa
{
    public class TokenResponse
    {
        public string JwtToken { get; set; }
        public string RefreshToken { get; set; }

        public TokenResponse() { }

        public TokenResponse(string jwtToken, string refreshToken)
        {
            JwtToken = jwtToken;
            RefreshToken = refreshToken;
        }

        public JwtPayload GetPayload()
        {
            var parts = JwtToken.Split('.');
            if (parts.Length != 3)
            {
                throw new ArgumentException("Invalid JWT token format.");
            }
            var payload = parts[1];

            // Pad the payload to make its length a multiple of 4, since Base64 requires it
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

            byte[] data = Convert.FromBase64String(payload);
            string decodedPayload = System.Text.Encoding.UTF8.GetString(data);

            return JsonConvert.DeserializeObject<JwtPayload>(decodedPayload);
        }

        public class JwtPayload
        {
            public string client_id { get; set; }
            public long nbf { get; set; }
            public long exp { get; set; }
            public long iat { get; set; }

        }
    }


}