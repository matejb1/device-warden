namespace device_warden.DTO;

public class EmptyResponse
{
    public string status { get; set; }
    public string time { get; set; }

    public static EmptyResponse voidOk()
    {
        EmptyResponse emptyResponse = new EmptyResponse();
        emptyResponse.status = "OK";
        emptyResponse.time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        return emptyResponse;
    }
}