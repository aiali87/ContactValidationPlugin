# ContactValidationPlugin

A Dynamics 365 / Dataverse plug-in that stops a Contact from being saved without any way to reach them.

## What it does

- Runs on Contact Create, pre-validation, synchronous.
- If both Email and Phone are empty, it blocks the save with the message: "Please add an email or a phone number before saving this Contact."
- If either Email or Phone is filled in, the Contact saves normally.

## Tested

- Contact with no email and no phone: blocked, not saved.
- Contact with email only: saved.
- Contact with phone only: saved.

## Tech

C#, .NET Framework 4.8, Microsoft.CrmSdk.CoreAssemblies, Dynamics 365 / Dataverse, Plug-in Registration Tool.
