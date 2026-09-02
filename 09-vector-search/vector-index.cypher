SHOW VECTOR INDEXES;

//If the index doesn't exist:

CREATE VECTOR INDEX fraud_document_embeddings
FOR (d:FraudDocument)
ON d.embedding
OPTIONS {
    indexConfig: {
        `vector.dimensions`: 768,
        `vector.similarity_function`: 'cosine'
    }
};
//Then verify:
SHOW VECTOR INDEXES;

//You should see:

fraud_document_embeddings