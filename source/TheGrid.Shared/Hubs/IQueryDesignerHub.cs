// <copyright file="IQueryDesignerHub.cs" company="BiglerNet">
// Copyright (c) BiglerNet. All rights reserved.
// </copyright>

namespace TheGrid.Shared.Hubs
{
    /// <summary>
    /// Contract for the notifications the query designer hub sends to its clients.
    /// </summary>
    public interface IQueryDesignerHub
    {
        /// <summary>
        /// Event that is fired when query results are finished processing.
        /// </summary>
        /// <param name="queryRefreshJobId">Unique identifier of the query refresh job that was completed.</param>
        /// <param name="queryId">Unique identifier of the query impacted by the refresh job.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public Task QueryResultsFinishedProcessing(long queryRefreshJobId, int queryId);

        /// <summary>
        /// Event that is fired when visualization options are updated.
        /// </summary>
        /// <param name="queryId">Unique ID of the query to send the update notification for.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        public Task VisualizationOptionsUpdated(int queryId);
    }
}
