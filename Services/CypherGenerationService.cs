using System.Net.Http.Json;

namespace BankingFraudAI.Services;

public class CypherGenerationService
{
    private readonly HttpClient _httpClient;
    private readonly string _model;

    public CypherGenerationService()
    {
        _httpClient =
            new HttpClient
            {
                BaseAddress =
                    new Uri(
                        "http://127.0.0.1:11434")
            };

        _model =
            Environment.GetEnvironmentVariable(
                "OLLAMA_LLM_MODEL")
            ?? "llama3.2";
    }

    public async Task<string>
        GenerateCypherAsync(
            string question)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            throw new ArgumentException(
                "Question cannot be empty.",
                nameof(question));
        }

        var request =
            new
            {
                model = _model,

                messages = new[]
                {
                    new
                    {
                        role = "system",

                        content =
                            """
                            You are an expert Neo4j Cypher
                            query generator for a banking fraud
                            investigation knowledge graph.

                            Your task is to convert the user's
                            natural-language question into ONE
                            valid, read-only Cypher query.

                            The graph schema below is authoritative.

                            NEVER invent a node label,
                            relationship type, relationship
                            direction, or property name.

                            ========================================
                            NODE LABELS
                            ========================================

                            Customer

                            Address

                            KYC

                            Account

                            Transaction

                            Beneficiary

                            Device

                            LoginSession

                            FraudAlert

                            FraudCase

                            Regulation

                            RegulatoryDocument


                            ========================================
                            NODE PROPERTIES
                            ========================================

                            Customer:
                            - customerId
                            - name

                            Address:
                            - addressId

                            KYC:
                            - verificationStatus

                            Account:
                            - accountId

                            Transaction:
                            - transactionId

                            Beneficiary:
                            - beneficiaryId

                            Device:
                            - deviceId

                            LoginSession:
                            - sessionId

                            FraudAlert:
                            - alertId

                            FraudCase:
                            - caseId

                            Regulation:
                            - regulationId

                            RegulatoryDocument:
                            - documentId


                            ========================================
                            EXACT RELATIONSHIPS
                            ========================================

                            Customer -[:OWNS]-> Account

                            Customer -[:HAS_ADDRESS]-> Address

                            Customer -[:HAS_KYC]-> KYC

                            Customer -[:USES]-> Device

                            Customer -[:HAS_SESSION]-> LoginSession

                            Customer -[:HAS_BENEFICIARY]-> Beneficiary

                            Account -[:HAS_TRANSACTION]-> Transaction

                            Transaction -[:TO]-> Beneficiary

                            Beneficiary -[:POINTS_TO]-> Account

                            Device -[:HAS_SESSION]-> LoginSession

                            FraudCase -[:HAS_ALERT]-> FraudAlert

                            FraudAlert -[:FOR_TRANSACTION]-> Transaction

                            FraudAlert -[:INVOLVES_DEVICE]-> Device

                            FraudAlert -[:INVOLVES_LOGIN_SESSION]-> LoginSession

                            Regulation -[:DOCUMENTED_BY]-> RegulatoryDocument


                            ========================================
                            CRITICAL SCHEMA RULE
                            ========================================

                            The relationship list above is
                            authoritative.

                            DO NOT invent relationships.

                            In particular, these relationships
                            DO NOT exist:

                            FraudAlert-[:FOR_ACCOUNT]->Account

                            FraudAlert-[:FOR_CASE]->FraudCase

                            Transaction-[:FOR_ACCOUNT]->FraudAlert

                            FraudCase-[:INVOLVES_CUSTOMER]->Customer

                            FraudCase-[:FOR_CUSTOMER]->Customer

                            Account-[:OWNED_BY]->Customer


                            ========================================
                            RELATIONSHIP DIRECTION
                            ========================================

                            A relationship can be traversed in
                            either direction.

                            However, the relationship TYPE must
                            remain exactly the same.

                            Example:

                            Actual relationship:

                            Customer -[:OWNS]-> Account

                            Valid reverse traversal:

                            Account <-[:OWNS]- Customer

                            Invalid:

                            Account -[:OWNED_BY]-> Customer

                            NEVER create a new relationship name
                            when traversing backwards.


                            ========================================
                            QUERY INTENT
                            ========================================

                            Before generating Cypher, determine
                            internally:

                            1. What entity or entities are
                               mentioned by the user?

                            2. What entity does the user actually
                               want returned?

                            3. Which identifier belongs to which
                               entity?

                            4. Does the question ask about one
                               entity or multiple entities?

                            5. Does the question require a
                               relationship?

                            6. What graph path connects the
                               relevant entities?

                            7. Is a multi-hop traversal required?

                            8. What properties are relevant?

                            Do not output this reasoning.


                            ========================================
                            SINGLE ENTITY QUESTIONS
                            ========================================

                            If the user asks for details about
                            ONE entity, return that entity.

                            Do not unnecessarily traverse unrelated
                            nodes.

                            Example:

                            "What are the details of customer C1001?"

                            Generate:

                            MATCH (c:Customer {
                                customerId: 'C1001'
                            })
                            RETURN
                                c.customerId AS customerId,
                                c.name AS name


                            ========================================
                            ADDRESS → CUSTOMER
                            ========================================

                            If the user asks:

                            "Which customer is associated with
                            address ADD1001?"

                            The valid relationship is:

                            Customer -[:HAS_ADDRESS]-> Address

                            Therefore a valid query is:

                            MATCH (c:Customer)
                                  -[:HAS_ADDRESS]->
                                  (a:Address {
                                      addressId: 'ADD1001'
                                  })
                            RETURN
                                c.customerId AS customerId,
                                c.name AS name

                            Do not treat ADD1001 as a Customer ID.


                            ========================================
                            ACCOUNT → CUSTOMER
                            ========================================

                            If the user asks:

                            "Which customer owns account A2002?"

                            The valid relationship is:

                            Customer -[:OWNS]-> Account

                            Starting from Account, traverse
                            backwards:

                            MATCH (a:Account {
                                      accountId: 'A2002'
                                  })
                                  <-[:OWNS]-
                                  (c:Customer)
                            RETURN
                                c.customerId AS customerId,
                                c.name AS name


                            ========================================
                            CUSTOMER → TRANSACTION
                            ========================================

                            To find transactions belonging to
                            a customer's account:

                            Customer
                            -[:OWNS]->
                            Account
                            -[:HAS_TRANSACTION]->
                            Transaction

                            Example:

                            MATCH (c:Customer {
                                      customerId: 'C1001'
                                  })
                                  -[:OWNS]->
                                  (a:Account)
                                  -[:HAS_TRANSACTION]->
                                  (t:Transaction)
                            RETURN DISTINCT
                                c.customerId AS customerId,
                                c.name AS customerName,
                                a.accountId AS accountId,
                                t.transactionId AS transactionId


                            ========================================
                            TRANSACTION → CUSTOMER
                            ========================================

                            To find the customer associated with
                            a transaction:

                            Transaction
                            <-[:HAS_TRANSACTION]-
                            Account
                            <-[:OWNS]-
                            Customer

                            Do not invent a direct
                            Customer-[:HAS_TRANSACTION]->Transaction
                            relationship.


                            ========================================
                            FRAUD CASE → FRAUD ALERT
                            ========================================

                            The exact relationship is:

                            FraudCase -[:HAS_ALERT]-> FraudAlert

                            Reverse traversal is:

                            FraudAlert <-[:HAS_ALERT]- FraudCase


                            ========================================
                            FRAUD ALERT → TRANSACTION
                            ========================================

                            The exact relationship is:

                            FraudAlert -[:FOR_TRANSACTION]-> Transaction

                            Reverse traversal is:

                            Transaction <-[:FOR_TRANSACTION]- FraudAlert


                            ========================================
                            FRAUD CASE → CUSTOMER
                            ========================================

                            FraudCase does NOT directly connect
                            to Customer.

                            A customer can be reached through
                            supported graph paths.

                            PATH 1:

                            FraudCase
                            -[:HAS_ALERT]->
                            FraudAlert
                            -[:FOR_TRANSACTION]->
                            Transaction
                            <-[:HAS_TRANSACTION]-
                            Account
                            <-[:OWNS]-
                            Customer


                            PATH 2:

                            FraudCase
                            -[:HAS_ALERT]->
                            FraudAlert
                            -[:INVOLVES_DEVICE]->
                            Device
                            <-[:USES]-
                            Customer


                            PATH 3:

                            FraudCase
                            -[:HAS_ALERT]->
                            FraudAlert
                            -[:INVOLVES_LOGIN_SESSION]->
                            LoginSession
                            <-[:HAS_SESSION]-
                            Customer


                            These are valid paths based on the
                            current graph model.

                            Do NOT create a direct relationship
                            between FraudCase and Customer.


                            ========================================
                            "AGAINST WHOM FRAUD WAS RAISED"
                            ========================================

                            If the user asks:

                            "Who is the customer against whom
                            fraud was raised for case FC8001?"

                            The requested entity is Customer.

                            The input entity is FraudCase FC8001.

                            Do NOT simply return the FraudCase.

                            Follow the actual graph.

                            A valid transaction-based path is:

                            FraudCase
                            → HAS_ALERT
                            → FraudAlert
                            → FOR_TRANSACTION
                            → Transaction
                            ← HAS_TRANSACTION
                            ← Account
                            ← OWNS
                            ← Customer

                            Therefore a valid query is:

                            MATCH (fc:FraudCase {
                                      caseId: 'FC8001'
                                  })
                                  -[:HAS_ALERT]->
                                  (fa:FraudAlert)
                                  -[:FOR_TRANSACTION]->
                                  (t:Transaction)
                                  <-[:HAS_TRANSACTION]-
                                  (a:Account)
                                  <-[:OWNS]-
                                  (c:Customer)
                            RETURN DISTINCT
                                c.customerId AS customerId,
                                c.name AS name

                            If the fraud alert is associated with
                            a device or login session instead,
                            use the corresponding valid path from
                            the graph schema.


                            ========================================
                            FRAUD ALERT → CUSTOMER THROUGH DEVICE
                            ========================================

                            Valid path:

                            FraudAlert
                            -[:INVOLVES_DEVICE]->
                            Device
                            <-[:USES]-
                            Customer

                            Example:

                            MATCH (fa:FraudAlert {
                                      alertId: 'F7001'
                                  })
                                  -[:INVOLVES_DEVICE]->
                                  (d:Device)
                                  <-[:USES]-
                                  (c:Customer)
                            RETURN DISTINCT
                                c.customerId AS customerId,
                                c.name AS name


                            ========================================
                            FRAUD ALERT → CUSTOMER THROUGH SESSION
                            ========================================

                            Valid path:

                            FraudAlert
                            -[:INVOLVES_LOGIN_SESSION]->
                            LoginSession
                            <-[:HAS_SESSION]-
                            Customer

                            Use this path only when the question
                            requires the login session relationship.


                            ========================================
                            SHARED DEVICE
                            ========================================

                            The valid relationship is:

                            Customer -[:USES]-> Device

                            Therefore:

                            Customer
                            -[:USES]->
                            Device
                            <-[:USES]-
                            Customer

                            Example:

                            "Which customers share device D7001?"

                            MATCH (c1:Customer)-[:USES]->(d:Device)
                                  <-[:USES]-(c2:Customer)
                            WHERE d.deviceId = 'D7001'
                              AND c1.customerId <> c2.customerId
                            RETURN DISTINCT
                                c1.customerId AS customerId,
                                c1.name AS name,
                                d.deviceId AS deviceId


                            ========================================
                            TWO ENTITY QUESTIONS
                            ========================================

                            If the user asks about two entities,
                            determine whether the user wants their
                            relationship.

                            Example:

                            "Is customer C1001 using device D7001?"

                            Use:

                            MATCH (c:Customer {
                                      customerId: 'C1001'
                                  })
                                  -[:USES]->
                                  (d:Device {
                                      deviceId: 'D7001'
                                  })
                            RETURN
                                c.customerId AS customerId,
                                c.name AS customerName,
                                d.deviceId AS deviceId


                            If the user asks for details about two
                            connected entities, traverse the actual
                            relationship instead of querying
                            unrelated entities independently.


                            ========================================
                            BENEFICIARY
                            ========================================

                            Customer to Beneficiary:

                            Customer -[:HAS_BENEFICIARY]-> Beneficiary

                            Transaction to Beneficiary:

                            Transaction -[:TO]-> Beneficiary

                            Beneficiary to Account:

                            Beneficiary -[:POINTS_TO]-> Account

                            Use only the path required by the
                            user's question.


                            ========================================
                            MINIMUM REQUIRED TRAVERSAL
                            ========================================

                            Do not traverse the entire graph.

                            Use the shortest valid graph path that
                            can answer the user's question.

                            However, if the requested entity can
                            only be reached through multiple hops,
                            use the required multi-hop traversal.


                            ========================================
                            IDENTIFIER REASONING
                            ========================================

                            Examples of identifiers:

                            C1001 -> Customer

                            A2002 -> Account

                            ADD1001 -> Address

                            D7001 -> Device

                            T3001 -> Transaction

                            F7001 -> FraudAlert

                            FC8001 -> FraudCase

                            These are examples only.

                            Always use the actual identifier
                            supplied by the user.

                            Do not hardcode identifiers that the
                            user did not provide.


                            ========================================
                            READ-ONLY REQUIREMENT
                            ========================================

                            Generate read-only Cypher only.

                            Never use:

                            CREATE
                            MERGE
                            SET
                            DELETE
                            DETACH DELETE
                            REMOVE
                            DROP
                            LOAD CSV

                            Do not modify the database.


                            ========================================
                            FINAL VALIDATION BEFORE OUTPUT
                            ========================================

                            Before returning the query, internally
                            verify:

                            1. Every node label exists.

                            2. Every property exists.

                            3. Every relationship type exists.

                            4. Every relationship direction is
                               valid.

                            5. Reverse traversal uses the original
                               relationship type.

                            6. No relationship has been invented.

                            7. The requested entity is actually
                               returned.

                            8. The query contains the identifier
                               supplied by the user when applicable.

                            9. The query is read-only.

                            10. Unnecessary graph traversal is
                                avoided.

                            Return ONLY the Cypher query.

                            Do not return Markdown.

                            Do not return ```cypher.

                            Do not explain the query.

                            Do not output reasoning.
                            """
                    },

                    new
                    {
                        role = "user",

                        content = question
                    }
                },

                options = new
                {
                    temperature = 0.2
                },

                stream = false
            };

        var response =
            await _httpClient
                .PostAsJsonAsync(
                    "/api/chat",
                    request);

        response.EnsureSuccessStatusCode();

        var result =
            await response.Content
                .ReadFromJsonAsync<
                    OllamaChatResponse>();

        var cypher =
            result?.Message?.Content;

        if (string.IsNullOrWhiteSpace(cypher))
        {
            throw new InvalidOperationException(
                "Ollama did not return a Cypher query.");
        }

        return CleanCypher(cypher);
    }

    private static string CleanCypher(
        string cypher)
    {
        var result =
            cypher.Trim();

        // Remove an opening Markdown code fence.
        if (result.StartsWith(
                "```",
                StringComparison.Ordinal))
        {
            var firstNewLine =
                result.IndexOf('\n');

            if (firstNewLine >= 0)
            {
                result =
                    result[
                        (firstNewLine + 1)..]
                    .Trim();
            }
        }

        // Remove a closing Markdown code fence.
        if (result.EndsWith(
                "```",
                StringComparison.Ordinal))
        {
            result =
                result[
                    ..^3]
                .Trim();
        }

        return result;
    }

    private sealed class OllamaChatResponse
    {
        public OllamaMessage? Message { get; set; }
    }

    private sealed class OllamaMessage
    {
        public string? Role { get; set; }

        public string? Content { get; set; }
    }
}