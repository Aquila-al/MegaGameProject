using UnityEngine;
using UnityEngine.UI;
using Biobreach.Player;

namespace Biobreach.UI
{
    [RequireComponent(typeof(Text))]
    public sealed class MovementHUD : MonoBehaviour
    {
        [SerializeField] PlayerMovement player;
        Text label;
        string previous;
        float nextSearch;
        public void Configure(PlayerMovement movement) { player = movement; }
        void Awake() { label = GetComponent<Text>(); }
        void Update()
        {
            if (player == null)
            {
                if (Time.unscaledTime < nextSearch) return;
                nextSearch = Time.unscaledTime + 1f;
                var players = FindObjectsOfType<PlayerMovement>();
                if (players.Length == 1) player = players[0];
                else return;
            }
            string value = string.Format("{0}   |   {1:0.0} m/s\nDASH {2}/{3}   |   AIR JUMP {4}",
                player.State.ToString().ToUpperInvariant(), player.CurrentSpeed,
                player.DashCharges, player.MaxDashCharges, player.ExtraJumps);
            if (value == previous) return;
            label.text = value; previous = value;
        }
    }
}
