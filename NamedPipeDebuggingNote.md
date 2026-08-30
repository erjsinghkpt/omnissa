# Named Pipe Communication Debugging Note

## Problem Summary

The EUC Agent service and UI were successfully connecting to the Windows Named Pipe, but command execution failed with repeated errors such as:

- "Pipe is broken."
- "The input does not contain any JSON tokens. Expected the input to start with a valid JSON token, when isFinalBlock is true"

The service appeared to start correctly, the UI could connect, and the request was being sent, but the response never arrived reliably. The result was that the UI could not complete any command, including WhoAmI.

---

## Root Cause

The issue was not in the request serialization or command logic itself. The real problem was in the server-side Named Pipe lifecycle.

The server was creating a new NamedPipeServerStream instance for each client connection, but those new pipe instances were not being configured with the same Windows ACL security rules as the original pipe created during initialization.

In other words:

- the initial pipe had the proper security settings,
- but the replacement server pipes created later did not,
- so the next client connection could be established incorrectly or break during message handling,
- and the service would fail to send a valid response back to the client.

This is the critical bug that caused the communication failures.

---

## Why It Was Hard to Spot

The system looked healthy from the outside:

- the UI said it was connected,
- the service was running,
- the command selection and menu logic worked,
- the request JSON was being created correctly,
- the server received the request in many cases.

Because the connection seemed successful, the issue looked like a message framing problem or a serialization problem. The actual issue was deeper: the pipe lifecycle and security setup were inconsistent.

---

## Debugging Approach

We traced the flow end-to-end:

1. UI opens a Named Pipe client connection.
2. Client sends serialized request JSON.
3. Server reads the request.
4. Server validates and processes it.
5. Server writes response JSON back to the pipe.
6. UI reads the response and deserializes it.

The failure happened in step 5. We added detailed logging around:

- request sending from the client,
- request reading on the server,
- response writing on the server,
- response reading on the client,
- pipe state checks such as IsMessageComplete.

This narrowed the failure to the server-side pipe handling rather than the command implementation itself.

---

## The Fix

The fix was to ensure every new NamedPipeServerStream instance created for a subsequent connection had the same ACL configuration:

- SYSTEM: FullControl
- Authenticated Users: ReadWrite

This was applied consistently to each replacement pipe before the server accepted the next client connection.

The server loop was also adjusted so it clearly handled:

- wait for connection,
- capture the connected pipe,
- create the next pipe with the correct ACLs,
- process the current client request,
- then continue the cycle safely.

This stabilized the request/response life cycle and prevented the broken-pipe behavior.

---

## Additional Logging Added

To make future debugging easier, we added structured log messages in both the service and the UI:

- [HandleClient] for request lifecycle tracking
- [ReadMessage] for pipe read diagnostics
- [WriteMessage] for pipe write diagnostics
- [Client] for client-side request/response tracing

These logs show:

- how many bytes were sent,
- whether a message was complete,
- whether the server wrote to the pipe successfully,
- what the response payload looked like.

---

## Final Outcome

After the fix, the communication path was restored and the UI could successfully call the service commands. The system now behaves as expected:

- the client connects,
- the request is sent,
- the service processes it,
- the response is written back,
- the UI reads and displays the result.

---

## Key Lesson

For Windows Named Pipes, it is not enough to create a pipe and assume it is valid. Every pipe instance must be configured consistently, especially when the server rotates or recreates pipe objects for new clients. Security and lifecycle correctness are essential for reliable message exchange.
