// RULE: cz-dotnet-0022 | InProc Session State
using System; using System.Web; using System.Web.SessionState;
namespace SyntheticLegacyCZDotNetApp.State
{
    public class InProcSession : IRequiresSessionState // VIOLATION cz-dotnet-0022: IRequiresSessionState — forces in-process session, broken across container replicas
    {
        public void StoreCart(HttpContext ctx, object cart) { ctx.Session["cart"] = cart; } // VIOLATION cz-dotnet-0022: HttpContext.Session["cart"] assignment — InProc session lost when container pod is replaced or request hits different replica
        public object LoadCart(HttpContext ctx) { return ctx.Session["cart"]; } // VIOLATION cz-dotnet-0022: reading from HttpContext.Session InProc — returns null when request routed to different container pod
        public void LoginUser(HttpContext ctx, string userId, object perms)
        {
            ctx.Session["userId"] = userId; // VIOLATION cz-dotnet-0022: storing authenticated user in InProc session — server-affinity required, breaks stateless container scaling
            ctx.Session["perms"]  = perms; // VIOLATION cz-dotnet-0022: storing permissions in InProc session — not replicated across container instances
        }
        public void SetWizardStep(HttpContext ctx, int step, object data) { ctx.Session["step_" + step] = data; } // VIOLATION cz-dotnet-0022: multi-step wizard state in InProc session — lost when container is recycled or request routed to sibling pod
        public void Logout(HttpContext ctx) { ctx.Session.Abandon(); } // VIOLATION cz-dotnet-0022: Session.Abandon() on InProc session — only invalidates this pod's copy, other pods retain stale session
    }
}
