using SynapseZipping;

const string baseUrl = "https://cdn.synapse.totalbs.dev";
//const string baseUrl = "https://synapsetest.totalbs.dev";

Console.WriteLine("Press 1 to run map settings, press 2 to run mod settings, press 3 to run bundle settings, press 4 to run all");
int input = Console.Read();

switch (input)
{
    case 49:
        MapHandling.Run(baseUrl);
        break;

    case 50:
        await ModHandling.Run(baseUrl);
        break;

    case 51:
        LobbyBundleHandling.Run(baseUrl);
        break;

    case 52:
        MapHandling.Run(baseUrl);
        await ModHandling.Run(baseUrl);
        LobbyBundleHandling.Run(baseUrl);
        break;
}
