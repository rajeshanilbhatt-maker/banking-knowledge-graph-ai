# GlobalBank — Business Requirements

## Overview

GlobalBank is a large retail bank with millions of customers,
accounts and financial transactions.

Customer, account, payment and fraud information is currently
distributed across several business systems.

The bank wants to build a central Knowledge Graph to connect
this information and provide better customer 360, fraud detection,
risk analysis and regulatory investigation capabilities.

## Customer Onboarding System

Responsible for:

- Creating customers
- Maintaining customer contact information
- Maintaining addresses
- Performing KYC verification

## Account Management System

Responsible for:

- Opening accounts
- Maintaining account information
- Associating accounts with customers

## Transaction System

Responsible for:

- Cash deposits
- Cash withdrawals
- Card payments
- Bank transfers
- Direct debits

## Payment System

Responsible for payment instructions initiated by customers.

A payment can move through:

Initiated → Processing → Approved → Completed

or:

Initiated → Processing → Failed

## Beneficiary System

Maintains beneficiaries registered by customers.

## Fraud and Risk System

Responsible for identifying suspicious activity such as:

- Multiple customers using the same device
- Multiple customers associated with the same address
- Suspicious transaction patterns
- Suspicious beneficiaries
- Potential fraud rings

## Business Questions

The Knowledge Graph should help answer:

1. What accounts, addresses, KYC information and beneficiaries
   are associated with a customer?

2. What transactions were performed by a customer?

3. Which customers are connected through the same device or address?

4. Are multiple customers connected through a common beneficiary,
   account or address?

5. Which accounts form suspicious transaction networks?

6. Why was a transaction flagged as suspicious?

7. Which customers or transactions are affected by a compliance rule?

## Future AI Capability

The bank wants to eventually use the Knowledge Graph together
with vector search, RAG, GraphRAG and LLMs to answer complex
investigation questions in natural language.