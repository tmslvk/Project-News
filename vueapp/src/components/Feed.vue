<template>
  <div class="feed-page container mt-5">
    <div class="field is-grouped is-grouped-multiline mb-4">
      <div class="control">
        <div class="select">
          <select
            :key="store.state.language"
            v-model="sort"
            @change="resetFeed"
          >
            <option value="trending">{{ texts.trending }}</option>
            <option value="best">{{ texts.best }}</option>
            <option value="old">{{ texts.old }}</option>
            <option value="latest">{{ texts.latest }}</option>
          </select>
        </div>
      </div>
    </div>

    <section class="section feed-container">
      <div class="container">
        <transition-group
          name="fade"
          tag="div"
        >
          <PostCard
            v-for="post in normalizedPosts"
            :key="post.id"
            :post="post"
            @like="handleLike"
          />
        </transition-group>
      </div>
    </section>

    <div
      v-if="loading"
      class="has-text-centered my-4"
    >
      <span class="loader"></span>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted } from "vue";
import { useStore } from "vuex";
import axios from "axios";
import PostCard from "../components/PostCard.vue";
import { textsData } from "../resources/translations.js";

const store = useStore();
const sort = ref("latest");
const page = ref(1);
const pageSize = 10;
const hasMore = ref(true);

const loading = computed(() => store.state.posts.loading);

const texts = computed(() => {
  const lang = (store.state.language || "en").toLowerCase();
  return textsData[lang] || textsData["en"];
});

const normalizedPosts = computed(() =>
  store.state.posts.posts.map((post) => ({
    ...post,
    author: { username: post.author?.username || post.username || "Unknown" },
    deletionStatus: post.deletionStatus ?? false,
    isLiked: post.isLiked ?? false,
    likesCount: post.likesCount ?? 0,
  }))
);

const loadPosts = async () => {
  if (!hasMore.value || loading.value) return;

  store.commit("posts/setLoading", true);

  try {
    let url = "https://localhost:7154/api/Profile";
    if (sort.value === "best") url += "/best";
    else if (sort.value === "trending") url += "/trending";
    else if (sort.value === "latest") url += "/latest";
    else if (sort.value === "old") url += "/old";

    const response = await axios.get(url, {
      params: { page: page.value, pageSize },
    });

    const postsData = Array.isArray(response.data.posts)
      ? response.data.posts
      : [];

    if (page.value === 1) {
      store.commit("posts/setPosts", postsData);
    } else {
      store.commit("posts/addPosts", postsData);
    }

    hasMore.value = postsData.length === pageSize;
    page.value++;
  } catch (err) {
    console.error("Failed to load posts:", err);
  } finally {
    store.commit("posts/setLoading", false);
  }
};

const resetFeed = () => {
  page.value = 1;
  hasMore.value = true;
  store.commit("posts/setPosts", []);
  loadPosts();
};

const handleLike = (post) => {
  store.dispatch("posts/toggleLike", { postId: post.id });
};

const onScroll = () => {
  if (window.innerHeight + window.scrollY >= document.body.offsetHeight - 300) {
    loadPosts();
  }
};

onMounted(() => {
  loadPosts();
  window.addEventListener("scroll", onScroll);
});

onUnmounted(() => {
  window.removeEventListener("scroll", onScroll);
});
</script>

<style scoped>
.feed-page {
  max-width: 800px;
  margin: 0 auto;
}

.loader {
  border: 4px solid #f3f3f3;
  border-top: 4px solid #3273dc;
  border-radius: 50%;
  width: 24px;
  height: 24px;
  animation: spin 0.8s linear infinite;
}

@keyframes spin {
  0% {
    transform: rotate(0deg);
  }
  100% {
    transform: rotate(360deg);
  }
}

.feed-container {
  padding-bottom: 80px;
}

.fade-enter-active,
.fade-leave-active {
  transition: all 0.5s ease;
}
.fade-enter-from,
.fade-leave-to {
  opacity: 0;
  transform: translateY(20px);
}
.fade-enter-to,
.fade-leave-from {
  opacity: 1;
  transform: translateY(0);
}
</style>
