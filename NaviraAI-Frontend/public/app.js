let queryCounter = 0;

function fillQuestion(text)
{
    document.getElementById("question").value = text;
}

async function askQuestion()
{
    const question =
        document.getElementById("question").value;

    if(!question)
        return;

    queryCounter++;

    document.getElementById("queryCount").innerText =
        queryCounter;

    const chatBox =
        document.getElementById("chatBox");

    const history =
        document.getElementById("history");

    history.innerHTML =
        `<li>${question}</li>` +
        history.innerHTML;

    chatBox.innerHTML +=
        `<div class="user">
            <b>You:</b> ${question}
        </div>`;

    chatBox.innerHTML +=
        `<div class="bot" id="typing">
            Analyzing intent...
        </div>`;

    try
    {
        const response =
            await fetch(
            `http://localhost:5183/api/query/ask?question=${encodeURIComponent(question)}`
            );

        const result =
            await response.text();

        document.getElementById("typing").remove();

        const match =
            question.match(/CC\d+/i);

        if(match)
        {
            document.getElementById("clientCode")
                .innerText =
                match[0];
        }

        chatBox.innerHTML +=
            `<div class="result-card">
                <b>NaviraAI</b><br><br>
                ${result}
            </div>`;
    }
    catch(error)
    {
        document.getElementById("typing").remove();

        chatBox.innerHTML +=
            `<div class="bot">
                Error: ${error}
            </div>`;
    }

    document.getElementById("question").value = "";

    chatBox.scrollTop =
        chatBox.scrollHeight;
}