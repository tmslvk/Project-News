<template>
  <section class="section">
    <div class="container">
      <div
        class="box has-text-centered"
        v-if="profile.username"
      >
        <h1 class="title">{{ profile.username }}</h1>
        <p class="subtitle has-text-grey">
          {{ texts.postsCount }}: {{ totalPosts }}
        </p>

        <button
          v-if="isOwnerProfile"
          class="button is-primary mt-3"
          @click="openCreate"
        >
          {{ texts.createPost }}
        </button>
      </div>

      <div v-if="posts.length">
        <PostCard
          v-for="post in posts"
          :key="post.id"
          :post="normalizePost(post)"
          @edit="openEdit"
          @delete="deletePost"
          @restore="restorePost"
          @toggle-like="handleLike"
        />
      </div>

      <div
        v-else
        class="notification is-warning has-text-centered"
      >
        <p>Постов пока нет</p>
      </div>
    </div>

    <div
      v-if="canLoadMore"
      class="has-text-centered mt-4"
    >
      <button
        class="button is-link is-fullwidth is-medium"
        @click="loadMore"
        :disabled="loading"
      >
        <span
          v-if="loading"
          class="spinner is-small"
        ></span>
        {{ loading ? 'Загружаем...' : texts.loadMore }}
      </button>
    </div>

    <EditPostModal
      v-model="modalVisible"
      :post="selectedPost"
      @saved="reloadCurrentPage"
    />

    <CreatePostModal
      :is-active="createModalVisible"
      @close="createModalVisible = false"
      @posted="reloadCurrentPage"
    />
  </section>
</template>

<script setup>
import { ref, computed, onMounted } from "vue";
import { useStore } from "vuex";
import { useRoute } from "vue-router";
import axios from "axios";
import { jwtDecode } from "jwt-decode";

import { textsData } from "../resources/translations";
import PostCard from "./PostCard.vue";
import EditPostModal from "./EditPostModal.vue";
import CreatePostModal from "./CreatePostModal.vue";

const store = useStore();
const route = useRoute();
const token = localStorage.getItem("token");

const texts = computed(
  () => textsData[store.state.language.toLowerCase()] || {}
);

const profile = ref({});
const posts = ref([]);
const totalPosts = ref(0);
const pageSize = 10;
const currentPage = ref(1);
const totalPages = ref(1);
const loading = ref(false);

const modalVisible = ref(false);
const selectedPost = ref(null);
const createModalVisible = ref(false);

let currentUserId = null;
if (token) {
  const decoded = jwtDecode(token);
  currentUserId =
    decoded[
      "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
    ];
}

const username = computed(() => route.params.username);

const isOwnerProfile = computed(() => {
  return (
    profile.value?.id && Number(profile.value.id) === Number(currentUserId)
  );
});

const normalizePost = (post) => ({
  ...post,
  author: {
    username: post.author?.username || post.username || "Unknown",
  },
  deletionStatus: post.deletionStatus ?? false,
  userId: post.userId,
  isLiked: post.isLiked ?? false,
  likesCount: post.likesCount ?? 0,
});

const loadProfile = async () => {
  try {
    const res = await axios.get(
      `https://localhost:7154/api/Profile/by-username/${username.value}`
    );

    profile.value = res.data || {};
    await loadPage(1);
  } catch (err) {
    console.error("Ошибка загрузки профиля:", err);
    profile.value = {};
  }
};

const loadPage = async (page = 1) => {
  try {
    currentPage.value = page;

    const res = await axios.get(
      `https://localhost:7154/api/Profile/${username.value}/posts`,
      {
        params: { page, pageSize },
        headers: token ? { Authorization: `Bearer ${token}` } : {},
      }
    );

    posts.value = res.data.posts || [];
    totalPosts.value = res.data.totalCount ?? posts.value.length;
    totalPages.value = Math.ceil(totalPosts.value / pageSize);

    store.commit("posts/mergePosts", posts.value);
  } catch (err) {
    console.error("Ошибка загрузки постов:", err);
    posts.value = [];
    totalPages.value = 1;
    currentPage.value = 1;
  }
};

const loadMore = async () => {
  if (loading.value || currentPage.value >= totalPages.value) return;

  loading.value = true;
  try {
    currentPage.value += 1;
    const res = await axios.get(
      `https://localhost:7154/api/Profile/${username.value}/posts`,
      {
        params: { page: currentPage.value, pageSize },
        headers: token ? { Authorization: `Bearer ${token}` } : {},
      }
    );
    posts.value = [...posts.value, ...res.data.posts];
  } catch (err) {
    console.error("Ошибка загрузки дополнительных постов:", err);
  } finally {
    loading.value = false;
  }
};

const canLoadMore = computed(() => {
  return currentPage.value < totalPages.value && !loading.value;
});

const openEdit = (post) => {
  selectedPost.value = post;
  modalVisible.value = true;
};

const openCreate = () => {
  createModalVisible.value = true;
};

const reloadCurrentPage = () => loadPage(currentPage.value);

const handleLike = async (post) => {
  await store.dispatch("posts/toggleLike", { postId: post.id });

  const updatedPost = store.state.posts.posts.find((p) => p.id === post.id);
  if (updatedPost) {
    const index = posts.value.findIndex((p) => p.id === updatedPost.id);
    if (index !== -1) posts.value[index] = { ...updatedPost };
  }
};

const deletePost = async (id) => {
  await axios.delete(`https://localhost:7154/api/Profile/post/${id}`, {
    headers: { Authorization: `Bearer ${token}` },
  });
  reloadCurrentPage();
};

const restorePost = async (id) => {
  await axios.post(
    `https://localhost:7154/api/Profile/restore/${id}`,
    {},
    { headers: { Authorization: `Bearer ${token}` } }
  );
  reloadCurrentPage();
};

onMounted(loadProfile);
</script>

<style scoped>
.card {
  margin-bottom: 20px;
}

.button:hover {
  background-color: #4fa3f7;
}

.spinner {
  border: 2px solid #f3f3f3;
  border-top: 2px solid #3273dc;
  border-radius: 50%;
  width: 16px;
  height: 16px;
  animation: spin 0.8s linear infinite;
  margin-right: 10px;
}

@keyframes spin {
  0% {
    transform: rotate(0deg);
  }
  100% {
    transform: rotate(360deg);
  }
}
</style>
