using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Bridget.Startup))]
namespace Bridget
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
