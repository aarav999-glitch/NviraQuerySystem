async function askQuestion() {

    const question =
        document.getElementById("question").value;

    if (!question)
        return;

    const chatBox =
        document.getElementById("chatBox");

    chatBox.innerHTML +=
        `<div class="user"><b>You:</b> ${question}</div>`;

    try {

        const response =
            await fetch(
                `http://localhost:5183/api/query/ask?question=${encodeURIComponent(question)}`
            );

        const result =
            await response.text();

        chatBox.innerHTML +=
            `<div class="bot"><b>NaviraAI:</b> ${result}</div>`;

    }
    catch(error){

        chatBox.innerHTML +=
            `<div class="bot"><b>Error:</b> ${error}</div>`;
    }

    document.getElementById("question").value = "";

    chatBox.scrollTop =
        chatBox.scrollHeight;
}