using System;
using Microsoft.Xrm.Sdk;

namespace ContactValidationPlugin
{
    public class ContactValidation : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            ITracingService tracingService =
                (ITracingService)serviceProvider.GetService(typeof(ITracingService));

            IPluginExecutionContext context =
                (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));

            tracingService.Trace("ContactValidation: Start");
            tracingService.Trace("Message: " + context.MessageName + ", Table: " + context.PrimaryEntityName);

            if (context.InputParameters.Contains("Target") &&
                context.InputParameters["Target"] is Entity)
            {
                Entity target = (Entity)context.InputParameters["Target"];

                if (target.LogicalName == "contact")
                {
                    string email = target.GetAttributeValue<string>("emailaddress1");
                    string phone = target.GetAttributeValue<string>("telephone1");

                    tracingService.Trace("Email: " + email);
                    tracingService.Trace("Phone: " + phone);

                    if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(phone))
                    {
                        tracingService.Trace("Validation: Contact has no email and no phone.");
                        throw new InvalidPluginExecutionException(
                            "Please add an email or a phone number before saving this Contact.");
                    }

                    tracingService.Trace("Validation passed.");
                }
            }

            tracingService.Trace("ContactValidation: End");
        }
    }
}