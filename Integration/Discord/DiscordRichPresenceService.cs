#if DISCORD_ENABLE && (!UNITY_WEBGL || UNITY_EDITOR)
using UnityEngine;
using Discord.Sdk;

namespace Void2610.UnityTemplate.Discord
{
    public class DiscordRichPresenceService
    {
        private readonly Client _client;
        private readonly Activity _activity;

        public DiscordRichPresenceService(Client client, string name, string url)
        {
            _client = client;
            _activity = new Activity();
            _activity.SetName(name);
            _activity.SetType(ActivityTypes.Playing);
            _activity.SetDetailsUrl(url);

            UpdateRichPresence();
        }

        public void SetDetails(string details)
        {
            // Discord SDK は 2 文字未満の文字列を拒否するため、未設定は null として渡す
            _activity.SetDetails(string.IsNullOrEmpty(details) ? null : details);
            UpdateRichPresence();
        }

        public void SetState(string state)
        {
            // Discord SDK は 2 文字未満の文字列を拒否するため、未設定は null として渡す
            _activity.SetState(string.IsNullOrEmpty(state) ? null : state);
            UpdateRichPresence();
        }

        public void SetUrl(string url)
        {
            _activity.SetDetailsUrl(url);
            UpdateRichPresence();
        }

        public void SetPartySize(string id, int size, int max)
        {
            var party = new ActivityParty();
            party.SetId(id);
            party.SetCurrentSize(size);
            party.SetMaxSize(max);
            _activity.SetParty(party);
            UpdateRichPresence();
        }

        private void UpdateRichPresence()
        {
            _client.UpdateRichPresence(_activity, result =>
            {
                if (!result.Successful())
                {
                    var detail = string.IsNullOrEmpty(result.Error()) ? result.Type().ToString() : result.Error();
                    // Discord クライアント未起動環境でも失敗するため Error ではなく Warning に留める
                    Debug.LogWarning($"Failed to update rich presence - {detail}");
                }
            });
        }
    }
}
#endif
