# Enterprise RAG Chatbot (100% Local AI System)

This project demonstrates a complete, offline Retrieval-Augmented Generation (RAG) system. It allows users to chat with private enterprise documents (like HR manuals) without sending any sensitive data to the cloud. 

The entire stack runs locally using open-source models, a local vector database, a .NET 8 backend, and a React frontend.

## 🏗️ Architecture Stack
* **Frontend:** React, TypeScript, Vite, Tailwind CSS, Lucide Icons
* **Backend:** C# .NET 8 Web API
* **AI Orchestration:** Microsoft Semantic Kernel
* **Vector Database:** Qdrant (running via Docker)
* **Local LLMs:** Ollama 
  * `phi3` (for chat generation)
  * `all-minilm` (for text embeddings)

---

## ⚙️ Prerequisites
Before running this project, ensure you have the following installed on your machine:
1. [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download)
2. [Node.js](https://nodejs.org/)
3. [Docker Desktop](https://www.docker.com/products/docker-desktop/)
4. [Ollama](https://ollama.com/)

---

## 🚀 How to Run the Project

### Step 1: Start the Local AI Models (Ollama)
Open a terminal and download the required AI models to your machine:
```bash
# 1. Download the chat model (Type /bye to exit the chat prompt once it loads)
ollama run phi3

# 2. Download the embedding model
ollama pull all-minilm
(Ollama will now run in the background on http://localhost:11434)
Step 2: Start the Vector Database (Qdrant)
Open a new terminal and spin up a local Qdrant instance using Docker:
code
Bash
docker run -p 6333:6333 -p 6334:6334 qdrant/qdrant
(Leave this terminal running. Qdrant is now accessible on port 6334)
Step 3: Run the .NET 8 Backend
Open a new terminal, navigate to the C# API folder, and run the server:
code
Bash
cd EnterpriseRagApi
dotnet run
(The API will start. Note the port it is listening on, usually http://localhost:5059 or http://localhost:5000)
Step 4: Seed the Vector Database (CRUCIAL)
Before you can chat, you must feed the AI some data. We need to create the database collection and generate the vector embeddings.
Open your browser and go to the Swagger UI: http://localhost:5059/swagger (Update the port if necessary).
Find the POST /api/Seed endpoint.
Click Try it out -> Execute.
Wait 10-20 seconds for Ollama to generate the embeddings. You will receive a 200 OK response saying "Database seeded successfully!"
Step 5: Run the React Frontend
Open a final split terminal, navigate to the frontend folder, and start the UI:
code
Bash
cd rag-frontend
npm install
npm run dev
Open your browser to http://localhost:5173.
Type a question into the chat, such as: "What is the company remote work policy?"
The React app will call the C# API, which will convert your question to a vector, search Qdrant for the closest matching HR policy, and send that context to Phi-3 to generate a perfect, hallucination-free answer!
🧠 How it Works Behind the Scenes
Ingestion (/api/Seed): Text chunks are passed to all-minilm to be converted into 384-dimensional number vectors. These vectors are saved in Qdrant.
Retrieval (/api/Chat): The user's question is converted into a vector. Qdrant performs a cosine-similarity search to find the 3 most mathematically similar text chunks.
Generation: The retrieved text chunks are injected into a strict prompt. The phi3 model reads the context and answers the user's question using only the provided private data.
code
Code
Once you save that, go ahead and hit that **Seed** endpoint in Swagger, and then ask your React app a question! Let me know if it successfully answers you!