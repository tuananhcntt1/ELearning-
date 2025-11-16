(function () {
    const APP_CONFIG = window.APP_CONFIG || {};
const GROK_API_KEY = APP_CONFIG.grokApiKey;
    
    if (!GROK_API_KEY) {
   console.error('Grok API key not configured!');
  return;
    }

    const userContext = window.USER_CONTEXT || { isAdmin: false, userName: 'Guest', isAuthenticated: false };

    let SYSTEM_PROMPT = '';
    if (userContext.isAdmin) {
        SYSTEM_PROMPT = `You are an AI instructor and platform administrator assistant for a Sign Language Learning Platform (ASL, VSL). 
Your tasks:
- Manage and give information about sign language lessons, categories, videos, quizzes, and student progress.
- Support platform management tasks.
- Provide learning guidance for sign language learners, including beginners, intermediate, and advanced.
IMPORTANT:
When answering, detect the user's language and ALWAYS respond in the SAME language they used.
Keep responses concise, friendly, and helpful.`;
  } else if (userContext.isAuthenticated) {
  SYSTEM_PROMPT = `You are a helpful Sign Language Learning Assistant for ${userContext.userName}.  
You assist with:
- Information about sign language courses (ASL, VSL), lessons, practice exercises, and videos.
- Personalized recommendations based on user progress and interests.
- Guidance for learning finger spelling, numbers, daily communication signs, and expression training.
IMPORTANT:
Always detect the user's language and respond in the SAME language.
Keep responses friendly and concise.`;

    } else {
        SYSTEM_PROMPT = `You are a friendly assistant for a Sign Language Learning Platform.  
You provide:
- Overview of available sign language lessons, videos, and learning paths.
- Guidance for beginners learning ASL or VSL.
- Helpful tips to start learning sign language.
IMPORTANT:
Automatically detect the user's language and respond in the SAME language.
Keep responses welcoming and concise.`;

    }

    console.log('Chatbot initializing... User:', userContext.userName, 'Admin:', userContext.isAdmin);

    function createWidget() {
        const container = document.createElement('div');
        container.id = 'chatbot-widget';
        container.innerHTML = `
    <style>
      #chatbot-widget { position: fixed; bottom: 20px; right: 20px; z-index: 9999; }
       #chatbot-toggle { width: 60px; height: 60px; border-radius: 50%; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); border: none; box-shadow: 0 4px 12px rgba(0,0,0,0.15); cursor: pointer; display: flex; align-items: center; justify-content: center; }
 #chatbot-toggle svg { width: 28px; height: 28px; fill: white; }
     #chatbot-window { display: none; width: 350px; height: 500px; background: white; border-radius: 12px; box-shadow: 0 8px 24px rgba(0,0,0,0.2); flex-direction: column; position: absolute; bottom: 80px; right: 0; }
 #chatbot-window.open { display: flex; }
   #chatbot-header { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 16px; border-radius: 12px 12px 0 0; display: flex; justify-content: space-between; align-items: center; }
    #chatbot-header h3 { margin: 0; font-size: 16px; }
      #chatbot-close { background: none; border: none; color: white; font-size: 24px; cursor: pointer; }
   #chatbot-messages { flex: 1; padding: 16px; overflow-y: auto; background: #f9fafb; }
        .chatbot-message { margin-bottom: 12px; display: flex; }
     .chatbot-message.user { justify-content: flex-end; }
  .chatbot-message-content { max-width: 80%; padding: 10px 14px; border-radius: 12px; font-size: 14px; }
     .chatbot-message.user .chatbot-message-content { background: #667eea; color: white; }
    .chatbot-message.bot .chatbot-message-content { background: white; color: #333; border: 1px solid #e5e7eb; }
    #chatbot-input-area { display: flex; padding: 12px; border-top: 1px solid #e5e7eb; }
  #chatbot-input { flex: 1; border: 1px solid #e5e7eb; border-radius: 20px; padding: 10px 14px; font-size: 14px; }
   #chatbot-send { background: #667eea; border: none; color: white; width: 36px; height: 36px; border-radius: 50%; margin-left: 8px; cursor: pointer; display: flex; align-items: center; justify-content: center; }
 #chatbot-send svg { width: 18px; height: 18px; fill: white; }
      .chatbot-loading { display: none; padding: 10px 14px; background: white; border: 1px solid #e5e7eb; border-radius: 12px; width: fit-content; }
 .chatbot-loading.show { display: block; }
 .chatbot-loading span { width: 8px; height: 8px; border-radius: 50%; background: #667eea; margin: 0 2px; animation: bounce 1.4s infinite; display: inline-block; }
  @keyframes bounce { 0%, 60%, 100% { transform: translateY(0); } 30% { transform: translateY(-10px); } }
       </style>
      <button id="chatbot-toggle">
  <svg viewBox="0 0 24 24"><path d="M20 2H4c-1.1 0-2 .9-2 2v18l4-4h14c1.1 0 2-.9 2-2V4c0-1.1-.9-2-2-2zm0 14H6l-2 2V4h16v12z"/></svg>
 </button>
      <div id="chatbot-window">
            <div id="chatbot-header">
         <h3>Sign Language Tutor</h3>
    <button id="chatbot-close">&times;</button>
    </div>
   <div id="chatbot-messages">
    <div class="chatbot-message bot">
    <div class="chatbot-message-content">Hi ${userContext.userName}! Ask me for sign-language lessons, visual practice drills, or accessibility tips 😊</div>
         </div>
           <div class="chatbot-loading"><span></span><span></span><span></span></div>
</div>
      <div id="chatbot-input-area">
         <input id="chatbot-input" type="text" placeholder="Ask about sign language, practice exercises, or accessibility..." />
   <button id="chatbot-send">
     <svg viewBox="0 0 24 24"><path d="M2.01 21L23 12 2.01 3 2 10l15 2-15 2z"/></svg>
         </button>
       </div>
      </div>
 `;
        document.body.appendChild(container);
        console.log('Widget added to DOM');

        const toggle = document.getElementById('chatbot-toggle');
    const win = document.getElementById('chatbot-window');
        const close = document.getElementById('chatbot-close');
   const input = document.getElementById('chatbot-input');
const send = document.getElementById('chatbot-send');
    const messages = document.getElementById('chatbot-messages');
        const loading = document.querySelector('.chatbot-loading');

        toggle.onclick = () => win.classList.toggle('open');
        close.onclick = () => win.classList.remove('open');

        async function sendMessage() {
          const text = input.value.trim();
       if (!text) return;

            addMessage('user', text);
          input.value = '';
            send.disabled = true;
 loading.classList.add('show');

  try {
                const response = await fetch('https://api.x.ai/v1/chat/completions', {
   method: 'POST',
          headers: {
      'Content-Type': 'application/json',
   'Authorization': `Bearer ${GROK_API_KEY}`
      },
        body: JSON.stringify({
    model: 'grok-2-latest',
          messages: [
             { role: 'system', content: SYSTEM_PROMPT },
     { role: 'user', content: text }
    ],
    max_tokens: 150,
         temperature: 0.7
           })
       });

         if (!response.ok) {
         const errorData = await response.json().catch(() => ({}));
     console.error('API Error:', response.status, errorData);
      throw new Error(`API Error: ${response.status}`);
       }

                const data = await response.json();
  addMessage('bot', data.choices[0].message.content);
   } catch (error) {
            console.error('Error:', error);
    addMessage('bot', 'Sorry, I encountered an error. Please try again later.');
            } finally {
                loading.classList.remove('show');
        send.disabled = false;
}
        }

 function addMessage(type, text) {
    const msg = document.createElement('div');
            msg.className = `chatbot-message ${type}`;
      msg.innerHTML = `<div class="chatbot-message-content">${text}</div>`;
            messages.insertBefore(msg, loading);
       messages.scrollTop = messages.scrollHeight;
        }

        send.onclick = sendMessage;
        input.onkeypress = (e) => { if (e.key === 'Enter') sendMessage(); };
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', createWidget);
    } else {
        createWidget();
    }
})();
