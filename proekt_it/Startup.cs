using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(proekt_it.Startup))]
namespace proekt_it
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
