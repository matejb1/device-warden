using device_warden.Interface;
using Microsoft.AspNetCore.Mvc;

namespace device_warden_srv.Service;

public class ShortcutService : IShortcutService
{
    public byte[] GenerateShortcut(int idRemoteProtocol)
    {
        // TODO: Get data from DB
        using (var ms = new MemoryStream())
        {
            using (TextWriter tw = new StreamWriter(ms))
            {
                tw.Write("TODO: Not implemented.");
                tw.Flush();
                ms.Position = 0;
            }
            return ms.ToArray();
        }
        return null;
    }
}