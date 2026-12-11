using Dao;
using Services;
using Main;

ICyberSentinelDao dao = new CyberSentinelDao();

ICyberSentinelService service =
    new CyberSentinelService(dao);

MainModule mainModule = new MainModule(service);

mainModule.Run();