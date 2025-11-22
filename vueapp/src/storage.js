import { createStore } from "vuex";
import posts from "./posts";
import axios from "axios";
import router from "./router";

export const store = createStore({
    modules: {
        posts
    },
    state: {
        user: null,
        accessToken: null,
        language: "EN",
    },
    mutations: {
        setUser(state, user) { state.user = user; },
        setAccessToken(state, token) { state.accessToken = token; },
        setLanguage(state, lang) { state.language = lang; },
    },
    actions: {
        async setUser({ commit }) {
            const token = localStorage.getItem("token");
            if (!token) { commit("setUser", null); return; }
            try {
                const { data: user } = await axios.get("https://localhost:7154/api/Auth/me", {
                    headers: { Authorization: `Bearer ${token}` }
                });
                commit("setUser", user);
            } catch {
                commit("setUser", null);
            }
        },
        async logout({ commit }) {
            localStorage.removeItem("token");
            commit("setUser", null);
            router.push({ path: '/LogIn' });
        },
        setLanguage({ commit }, lang) { commit("setLanguage", lang); },
    }
});
