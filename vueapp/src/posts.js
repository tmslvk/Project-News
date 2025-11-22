// store/modules/posts.js
import axios from "axios";
import { jwtDecode } from "jwt-decode";

export default {
    namespaced: true,
    state: () => ({
        posts: [],
        loading: false,
        error: null,
    }),
    getters: {
        getPostById: (state) => (id) => state.posts.find((p) => p.id === id),
    },
    mutations: {
        setPosts(state, posts) {
            state.posts = posts;
        },
        addPosts(state, posts) {
            posts.forEach(p => {
                if (!state.posts.find(existing => existing.id === p.id)) {
                    state.posts.push(p);
                }
            });
        },
        updatePost(state, updatedPost) {
            const index = state.posts.findIndex((p) => p.id === updatedPost.id);
            if (index !== -1) state.posts[index] = updatedPost;
        },
        mergePosts(state, posts) {
            posts.forEach(p => {
                const index = state.posts.findIndex(existing => existing.id === p.id);
                if (index !== -1) {
                    state.posts[index] = { ...state.posts[index], ...p };
                } else {
                    state.posts.push(p);
                }
            });
        },
        setLoading(state, val) {
            state.loading = val;
        },
        setError(state, val) {
            state.error = val;
        },
    },
    actions: {
        async fetchPosts({ commit }, { page = 1, pageSize = 10, sort = "latest" } = {}) {
            commit("setLoading", true);
            commit("setError", null);
            try {
                const res = await axios.get("https://localhost:7154/api/Feed", {
                    params: { page, pageSize, sort },
                });
                commit("addPosts", res.data);
            } catch (err) {
                commit("setError", err.response?.data || "Ошибка загрузки постов");
            } finally {
                commit("setLoading", false);
            }
        },
        async toggleLike({ commit, state }, { postId }) {
            const token = localStorage.getItem("token");
            if (!token) return;

            const userId = jwtDecode(token)["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"];
            const post = state.posts.find((p) => p.id === postId);
            if (!post) return;

            try {
                if (!post.isLiked) {
                    await axios.post(`https://localhost:7154/api/Like/${postId}/like`, {}, {
                        headers: { Authorization: `Bearer ${token}` }
                    });
                    commit("updatePost", { ...post, isLiked: true, likesCount: post.likesCount + 1 });
                } else {
                    await axios.post(`https://localhost:7154/api/Like/${postId}/dislike`, {}, {
                        headers: { Authorization: `Bearer ${token}` }
                    });
                    commit("updatePost", { ...post, isLiked: false, likesCount: post.likesCount - 1 });
                }
            } catch (err) {
                console.error("Ошибка лайка:", err);
            }
        },
    },
};
