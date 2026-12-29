// <copyright file="QueryDesignerHub.cs" company="BiglerNet">
// Copyright (c) BiglerNet. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using TheGrid.Shared.Hubs;

namespace TheGrid.Services.Hubs
{
    /// <summary>
    /// SignalR hub to assist with query design.
    /// </summary>
    /// <remarks>
    /// The hub only pushes notifications from the server, so it deliberately exposes no methods for clients to call.
    /// </remarks>
    [Authorize]
    public class QueryDesignerHub : Hub<IQueryDesignerHub>
    {
    }
}
