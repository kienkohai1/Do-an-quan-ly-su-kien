(function () {
    "use strict";

    const root = document.getElementById("chatWidgetRoot");
    if (!root) return;

    const endpoint = root.getAttribute("data-endpoint") || "/ChatProxy/Send";
    const currentEventId = root.getAttribute("data-current-event-id") || "";
    const userScope = root.getAttribute("data-user-scope") || "guest";
    const storageKey = "etai_chat_" + userScope;

    const toggleBtn = document.getElementById("chatWidgetToggle");
    const panel = document.getElementById("chatWidgetPanel");
    const closeBtn = document.getElementById("chatCloseBtn");
    const newSessionBtn = document.getElementById("chatNewSessionBtn");
    const messagesEl = document.getElementById("chatMessages");
    const chipsContainer = document.getElementById("chatQuickChips");
    const form = document.getElementById("chatWidgetForm");
    const inputEl = document.getElementById("chatMessageInput");
    const sendBtn = document.getElementById("chatSendBtn");
    const tokenInput = form ? form.querySelector('input[name="__RequestVerificationToken"]') : null;

    let isBusy = false;
    let lastFailedMessage = "";
    let state = loadState();

    function createSessionId() {
        if (window.crypto && typeof window.crypto.randomUUID === "function") {
            return "sess_" + window.crypto.randomUUID().replace(/-/g, "").slice(0, 16);
        }
        return "sess_" + Date.now().toString(36) + Math.random().toString(36).slice(2, 8);
    }

    function loadState() {
        try {
            const raw = sessionStorage.getItem(storageKey);
            if (raw) {
                const parsed = JSON.parse(raw);
                if (parsed && typeof parsed.sessionId === "string" && Array.isArray(parsed.messages)) {
                    return parsed;
                }
            }
        } catch { }
        return { sessionId: createSessionId(), messages: [] };
    }

    function saveState() {
        try {
            if (state.messages.length > 24) {
                state.messages = state.messages.slice(-24);
            }
            sessionStorage.setItem(storageKey, JSON.stringify(state));
        } catch { }
    }

    function escapeHtml(text) {
        return String(text || "")
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;")
            .replace(/'/g, "&#39;");
    }

    function formatMarkdownSafe(text) {
        let safe = escapeHtml(text);
        safe = safe.replace(/`([^`\n]+)`/g, "<code>$1</code>");
        safe = safe.replace(/\*\*([^*\n]+)\*\*/g, "<strong>$1</strong>");
        safe = safe.replace(/\n/g, "<br>");
        return safe;
    }

    function formatPriceVnd(amount) {
        const num = Number(amount) || 0;
        if (num <= 0) return "Miễn phí";
        return num.toLocaleString("vi-VN") + " ₫";
    }

    function formatStartTime(isoStr) {
        if (!isoStr) return "";
        try {
            const dt = new Date(isoStr);
            if (isNaN(dt.getTime())) return isoStr;
            return dt.toLocaleString("vi-VN", {
                day: "2-digit",
                month: "2-digit",
                year: "numeric",
                hour: "2-digit",
                minute: "2-digit"
            });
        } catch {
            return isoStr;
        }
    }

    function renderWelcomeIfEmpty() {
        if (state.messages.length > 0) return;
        appendMessageDom({
            role: "assistant",
            text: "Xin chào! Tôi là trợ lý AI của **EventTicketingAI**. Bạn cần tìm sự kiện, kiểm tra hạng vé còn trống, xem đơn hàng hay hỏi chính sách hoàn vé?",
            cards: [],
            escalated: false
        }, false);
    }

    function renderAllMessages() {
        messagesEl.innerHTML = "";
        renderWelcomeIfEmpty();
        state.messages.forEach(function (m) {
            appendMessageDom(m, false);
        });
        scrollToBottom();
    }

    function buildEventCardElement(card) {
        const cardEl = document.createElement("div");
        cardEl.className = "chat-event-card";

        const titleEl = document.createElement("div");
        titleEl.className = "fw-bold text-dark small mb-1";
        titleEl.textContent = card.title || "Sự kiện";
        cardEl.appendChild(titleEl);

        const metaEl = document.createElement("div");
        metaEl.className = "text-muted mb-2";
        metaEl.style.fontSize = "0.75rem";
        const timePart = card.start_time ? formatStartTime(card.start_time) : "";
        const cityPart = card.city || "";
        metaEl.textContent = [cityPart, timePart].filter(Boolean).join(" · ");
        cardEl.appendChild(metaEl);

        const footerEl = document.createElement("div");
        footerEl.className = "d-flex justify-content-between align-items-center gap-2";

        const leftInfo = document.createElement("div");
        leftInfo.className = "small";
        const priceSpan = document.createElement("span");
        priceSpan.className = "fw-bold text-primary me-1";
        priceSpan.textContent = formatPriceVnd(card.min_price);
        leftInfo.appendChild(priceSpan);

        const availSpan = document.createElement("span");
        availSpan.className = "badge badge-soft-success rounded-pill";
        availSpan.style.fontSize = "0.68rem";
        availSpan.textContent = "Còn " + (Number(card.available_tickets) || 0) + " vé";
        leftInfo.appendChild(availSpan);

        footerEl.appendChild(leftInfo);

        const rawUrl = String(card.detail_url || "");
        if (rawUrl.startsWith("/")) {
            const link = document.createElement("a");
            link.href = rawUrl;
            link.className = "btn btn-sm btn-soft-primary py-1 px-2 text-nowrap";
            link.style.fontSize = "0.74rem";
            link.textContent = "Xem & Đặt vé →";
            footerEl.appendChild(link);
        }

        cardEl.appendChild(footerEl);
        return cardEl;
    }

    function appendMessageDom(msg, shouldScroll) {
        const wrapper = document.createElement("div");
        wrapper.className = "chat-msg-row " + (msg.role === "user" ? "chat-msg-user" : "chat-msg-ai");

        const bubble = document.createElement("div");
        bubble.className = msg.role === "user" ? "chat-bubble-user" : "chat-bubble-ai";

        if (msg.role === "user") {
            bubble.textContent = msg.text || "";
        } else {
            const textDiv = document.createElement("div");
            textDiv.innerHTML = formatMarkdownSafe(msg.text || "");
            bubble.appendChild(textDiv);

            if (msg.escalated) {
                const escBadge = document.createElement("div");
                escBadge.className = "chat-escalated-note mt-2";
                escBadge.innerHTML = '<i class="bi bi-headset me-1"></i>Đã chuyển tiếp sang bộ phận CSKH';
                bubble.appendChild(escBadge);
            }

            if (Array.isArray(msg.cards) && msg.cards.length > 0) {
                const cardsWrap = document.createElement("div");
                cardsWrap.className = "d-flex flex-column gap-2 mt-2";
                msg.cards.forEach(function (c) {
                    cardsWrap.appendChild(buildEventCardElement(c));
                });
                bubble.appendChild(cardsWrap);
            }
        }

        wrapper.appendChild(bubble);
        messagesEl.appendChild(wrapper);
        if (shouldScroll !== false) {
            scrollToBottom();
        }
    }

    function appendErrorWithRetry(errorText, retryText) {
        const wrapper = document.createElement("div");
        wrapper.className = "chat-msg-row chat-msg-ai";

        const bubble = document.createElement("div");
        bubble.className = "chat-bubble-ai border-danger-subtle bg-danger-subtle text-danger";

        const msgSpan = document.createElement("div");
        msgSpan.className = "small";
        msgSpan.textContent = errorText;
        bubble.appendChild(msgSpan);

        if (retryText) {
            const retryBtn = document.createElement("button");
            retryBtn.type = "button";
            retryBtn.className = "btn btn-sm btn-outline-danger mt-2 py-0 px-2";
            retryBtn.style.fontSize = "0.75rem";
            retryBtn.textContent = "Thử lại";
            retryBtn.addEventListener("click", function () {
                wrapper.remove();
                sendMessage(retryText, true);
            });
            bubble.appendChild(retryBtn);
        }

        wrapper.appendChild(bubble);
        messagesEl.appendChild(wrapper);
        scrollToBottom();
    }

    function showTyping() {
        const wrapper = document.createElement("div");
        wrapper.id = "chatTypingRow";
        wrapper.className = "chat-msg-row chat-msg-ai";
        wrapper.innerHTML =
            '<div class="chat-bubble-ai"><div class="chat-typing-dots"><span></span><span></span><span></span></div></div>';
        messagesEl.appendChild(wrapper);
        scrollToBottom();
    }

    function hideTyping() {
        const el = document.getElementById("chatTypingRow");
        if (el) el.remove();
    }

    function scrollToBottom() {
        messagesEl.scrollTop = messagesEl.scrollHeight;
    }

    function openPanel() {
        panel.classList.remove("d-none");
        toggleBtn.setAttribute("aria-expanded", "true");
        inputEl.focus();
        scrollToBottom();
    }

    function closePanel() {
        panel.classList.add("d-none");
        toggleBtn.setAttribute("aria-expanded", "false");
    }

    async function sendMessage(text, isRetry) {
        const clean = (text || "").trim();
        if (!clean || isBusy) return;

        isBusy = true;
        sendBtn.disabled = true;
        lastFailedMessage = clean;

        if (!isRetry) {
            const userMsg = { role: "user", text: clean };
            state.messages.push(userMsg);
            saveState();
            appendMessageDom(userMsg, true);
            inputEl.value = "";
            inputEl.style.height = "auto";
        }

        showTyping();

        try {
            const headers = { "Content-Type": "application/json" };
            if (tokenInput && tokenInput.value) {
                headers["RequestVerificationToken"] = tokenInput.value;
            }

            const res = await fetch(endpoint, {
                method: "POST",
                headers: headers,
                body: JSON.stringify({
                    session_id: state.sessionId,
                    message: clean,
                    current_event_id: currentEventId || null
                })
            });

            hideTyping();

            let data = null;
            try {
                data = await res.json();
            } catch {
                data = null;
            }

            if (!res.ok) {
                const errMsg = (data && data.error)
                    ? data.error
                    : "Không thể nhận phản hồi từ trợ lý AI (" + res.status + ").";
                appendErrorWithRetry(errMsg, lastFailedMessage);
                return;
            }

            const aiMsg = {
                role: "assistant",
                text: (data && data.reply_text) || "Tôi chưa nhận được nội dung phản hồi.",
                cards: (data && Array.isArray(data.cards)) ? data.cards : [],
                escalated: Boolean(data && data.escalated)
            };
            state.messages.push(aiMsg);
            saveState();
            appendMessageDom(aiMsg, true);
        } catch {
            hideTyping();
            appendErrorWithRetry("Lỗi kết nối mạng tới máy chủ.", lastFailedMessage);
        } finally {
            isBusy = false;
            sendBtn.disabled = false;
            inputEl.focus();
        }
    }

    toggleBtn.addEventListener("click", function () {
        if (panel.classList.contains("d-none")) {
            openPanel();
        } else {
            closePanel();
        }
    });

    closeBtn.addEventListener("click", closePanel);

    newSessionBtn.addEventListener("click", function () {
        if (isBusy) return;
        state = { sessionId: createSessionId(), messages: [] };
        saveState();
        renderAllMessages();
    });

    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape" && !panel.classList.contains("d-none")) {
            closePanel();
        }
    });

    if (chipsContainer) {
        chipsContainer.querySelectorAll(".chat-chip").forEach(function (chip) {
            chip.addEventListener("click", function () {
                const prompt = chip.getAttribute("data-prompt") || chip.textContent;
                sendMessage(prompt, false);
            });
        });
    }

    inputEl.addEventListener("keydown", function (e) {
        if (e.key === "Enter" && !e.shiftKey) {
            e.preventDefault();
            sendMessage(inputEl.value, false);
        }
    });

    inputEl.addEventListener("input", function () {
        inputEl.style.height = "auto";
        inputEl.style.height = Math.min(inputEl.scrollHeight, 96) + "px";
    });

    form.addEventListener("submit", function (e) {
        e.preventDefault();
        sendMessage(inputEl.value, false);
    });

    renderAllMessages();
})();
