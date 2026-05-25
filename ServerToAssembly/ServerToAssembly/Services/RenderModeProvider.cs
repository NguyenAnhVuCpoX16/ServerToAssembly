using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace ServerToAssembly.Services;

public class RenderModeProvider(IHttpContextAccessor httpContextAccessor)
{
    public const string WasmPreferenceCookie = "PreferWebAssembly";

    public IComponentRenderMode Current =>
        httpContextAccessor.HttpContext?.Request.Cookies.ContainsKey(WasmPreferenceCookie) == true
            ? RenderMode.InteractiveWebAssembly
            : RenderMode.InteractiveServer;

    public bool PrefersWebAssembly =>
        httpContextAccessor.HttpContext?.Request.Cookies.ContainsKey(WasmPreferenceCookie) == true;
}
