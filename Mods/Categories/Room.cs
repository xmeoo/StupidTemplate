using Photon.Pun;

namespace StupidTemplate.Mods.Categories
{
    internal class Room
    {
        public static void Disconnect()
        {
            PhotonNetwork.Disconnect();
        }
    }
}