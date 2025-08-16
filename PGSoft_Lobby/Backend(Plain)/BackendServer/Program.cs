using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Topshelf;

namespace BackendServer
{
    class Program
    {
        static void Main(string[] args)
        {
            HostFactory.Run(x => {

                x.Service<CommService>(serviceConfig => {
                    serviceConfig.ConstructUsing(name => new CommService());
                    serviceConfig.WhenStarted(os => os.Start());
                    serviceConfig.WhenStopped(os => os.StopAsync().Wait());
                });

                x.RunAsLocalSystem();

                x.SetDescription("PGSoft for GIT IGaming Solution");
                x.SetServiceName("PGSoft");
                x.SetDisplayName("PGSoft");
                x.StartAutomatically();
            });
        }
    }
}
