using SynapseZipping;

Console.WriteLine("Press 1 to run map settings, press 2 to run mod settings, press 3 to run bundle settings, press 4 to run all");
int input = Console.Read();

switch (input)
{
    case 49:
        MapHandling.Run();
        break;

    case 50:
        await ModHandling.Run();
        break;

    case 51:
        LobbyBundleHandling.Run();
        break;

    case 52:
        MapHandling.Run();
        await ModHandling.Run();
        LobbyBundleHandling.Run();
        break;
}
