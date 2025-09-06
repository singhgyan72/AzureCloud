using System;
using Azure.Storage.Queues.Models;
using AzureFunction.Data;
using AzureFunction.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace AzureFunction;

public class OnQueueTriggerUpdateDatabase
{
    private readonly ILogger<OnQueueTriggerUpdateDatabase> _logger;
    private readonly ApplicationDbContext _dbContext;

    public OnQueueTriggerUpdateDatabase(ILogger<OnQueueTriggerUpdateDatabase> logger, ApplicationDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    [Function(nameof(OnQueueTriggerUpdateDatabase))]
    public void Run([QueueTrigger("SalesRequestInBound", Connection = "AzureWebJobsStorage")] QueueMessage message)
    {
        string messageBody = message.Body.ToString();
        SalesRequest salesRequest = JsonConvert.DeserializeObject<SalesRequest>(messageBody);
        if (salesRequest != null)
        {
            salesRequest.Status = "";
            _dbContext.SalesRequests.Add(salesRequest);
            _dbContext.SaveChanges();
        }
        else
        {
            _logger.LogWarning($"Failed to deserialize the message body: {messageBody}");
        }
    }
}