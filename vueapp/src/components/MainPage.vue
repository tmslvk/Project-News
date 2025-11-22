  <template>
  <div class="container mt-6">
    <section class="hero is-primary">
      <div class="hero-body">
        <p class="title">{{ texts.lastAdminPosts }}</p>
      </div>
    </section>

    <section class="section">
      <div
        v-if="loading"
        class="has-text-centered py-6"
      >
        <button class="button is-loading is-large is-white"></button>
      </div>

      <div
        v-if="error"
        class="notification is-danger"
      >
        {{ error }}
      </div>

      <div v-if="posts.length">
        <PostCard
          v-for="post in posts"
          :key="post.id"
          :post="post"
          @toggle-like="handleLike"
        />
      </div>

      <div
        v-else-if="!loading"
        class="has-text-centered has-text-grey py-6"
      >
        {{ texts.noPostsMainPage }}
      </div>
    </section>
  </div>
</template>

  <script setup>
import { ref, onMounted, computed } from "vue";
import axios from "axios";
import PostCard from "../components/PostCard.vue";
import { textsData } from "../resources/translations.js";
import { useStore } from "vuex";

const posts = ref([]);
const loading = ref(false);
const error = ref(null);

const store = useStore();

const texts = computed(
  () => textsData[store.state.language.toLowerCase()] || {}
);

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

const loadAdminPosts = async () => {
  loading.value = true;
  error.value = null;

  try {
    const username = "tm_slvk";

    const res = await axios.get(
      `https://localhost:7154/api/Profile/${username}/posts?page=1&pageSize=1000`
    );

    const postsArr = res.data.posts || [];

    const latest = postsArr
      .sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt))
      .slice(0, 3)
      .map((p) => normalizePost(p));

    posts.value = latest;

    store.commit("posts/mergePosts", latest);
  } catch (err) {
    console.error(err);
    error.value = err.response?.data || texts.errorLoadingPosts;
  } finally {
    loading.value = false;
  }
};

const handleLike = async (post) => {
  await store.dispatch("posts/toggleLike", { postId: post.id });

  const updated = store.state.posts.posts.find((p) => p.id === post.id);
  if (!updated) return;

  const index = posts.value.findIndex((p) => p.id === post.id);
  if (index !== -1) posts.value[index] = { ...updated };
};

onMounted(loadAdminPosts);
</script>

  <style scoped>
.container {
  max-width: 900px;
}
.title {
  color: var(--bulma-title-color) rgb(204, 203, 199);
}
</style>
