<template>
  <div
    v-if="post && post.id"
    class="card my-5 post-card"
    :class="{ 'is-deleted': post.deletionStatus }"
  >
    <header class="card-header is-flex is-justify-content-space-between is-align-items-center px-4 py-3">
      <div class="card-header-title p-0">
        <router-link
          v-if="post.author && post.author.username"
          :to="`/profile/${post.author.username}`"
          class="has-text-link has-text-weight-semibold"
        >
          {{ post.author.username }}
        </router-link>

      </div>

      <div
        class="buttons mr-3"
        style="margin-bottom:0"
      >
        <div v-if="isOwner">
          <button
            v-if="!post.deletionStatus"
            class="button is-white is-small"
            @click="$emit('edit', post)"
            title="Редактировать"
          >
            <span class="icon has-text-info"><i class="fas fa-pen"></i></span>
          </button>

          <button
            v-if="!post.deletionStatus"
            class="button is-white is-small"
            @click="$emit('delete', post.id)"
            title="Удалить"
          >
            <span class="icon has-text-danger"><i class="fas fa-trash"></i></span>
          </button>

          <button
            v-if="post.deletionStatus"
            class="button is-white is-small"
            @click="$emit('restore', post.id)"
            title="Восстановить"
          >
            <span class="icon has-text-success"><i class="fas fa-rotate-right"></i></span>
          </button>
        </div>
        <small class="has-text-grey is-size-7">{{ formattedDate }}</small>
      </div>
    </header>

    <div
      v-if="post.imageUrl"
      class="card-image"
    >
      <figure class="image is-16by9">
        <img
          :src="post.imageUrl"
          :alt="post.title || ''"
        />
      </figure>
    </div>

    <div class="card-content">
      <div class="content">
        <h3 class="title is-4">{{ post.title || '' }}</h3>
        <p
          v-if="post.subtitle"
          class="subtitle is-6 has-text-grey"
        >{{ post.subtitle }}</p>

        <transition name="expand">
          <div
            :key="expanded"
            class="expand-wrapper"
          >
            <div
              v-if="expanded"
              class="full-content"
            >{{ post.content || '' }}</div>
            <div
              v-else
              class="short-content"
            >
              {{ shortContent }}
              <span v-if="post.content && post.content.length > 200">...</span>
            </div>
          </div>
        </transition>
      </div>
    </div>

    <footer class="card-footer is-flex is-justify-content-space-between">
      <a
        class="card-footer-item like-button"
        @click="toggleLike"
      >
        <span
          class="icon"
          :class="{'liked': post.isLiked, 'animate-like': likeAnimating}"
        >
          <i class="fas fa-heart"></i>
        </span>
        <span>{{ post.likesCount || 0 }}</span>
      </a>
      <a
        class="card-footer-item"
        @click="expanded = !expanded"
      >
        {{ expanded ? texts.collapse : texts.expand }}
      </a>
    </footer>
  </div>
</template>

<script setup>
import { ref, computed } from "vue";
import { useStore } from "vuex";
import { textsData } from "../resources/translations";
import { jwtDecode } from "jwt-decode";
import axios from "axios";

const props = defineProps({
  post: { type: Object, required: true, default: () => ({}) },
});

const store = useStore();
const texts = computed(
  () => textsData[store.state.language.toLowerCase()] || {}
);

const expanded = ref(false);
const likeAnimating = ref(false);

const shortContent = computed(() =>
  props.post.content ? props.post.content.slice(0, 200) : ""
);

const formattedDate = computed(() => {
  if (!props.post.createdAt) return "";
  const date = new Date(props.post.createdAt);
  return date.toLocaleString(
    store.state.language === "RU" ? "ru-RU" : "en-US",
    {
      day: "2-digit",
      month: "2-digit",
      year: "numeric",
      hour: "2-digit",
      minute: "2-digit",
    }
  );
});

let currentUserId = null;
const token = localStorage.getItem("token");
if (token) {
  const decoded = jwtDecode(token);
  currentUserId =
    decoded[
      "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
    ];
}
const isOwner = computed(() => props.post.userId === Number(currentUserId));

const toggleLike = async () => {
  if (!token)
    return alert("Только авторизованные пользователи могут ставить лайки");

  likeAnimating.value = true;
  setTimeout(() => (likeAnimating.value = false), 300);

  try {
    if (props.post.isLiked) {
      await axios.post(
        `https://localhost:7154/api/Like/${props.post.id}/dislike`,
        {},
        { headers: { Authorization: `Bearer ${token}` } }
      );
      props.post.isLiked = false;
      props.post.likesCount = Math.max(0, (props.post.likesCount || 0) - 1);
    } else {
      await axios.post(
        `https://localhost:7154/api/Like/${props.post.id}/like`,
        {},
        { headers: { Authorization: `Bearer ${token}` } }
      );
      props.post.isLiked = true;
      props.post.likesCount = (props.post.likesCount || 0) + 1;
    }
  } catch (err) {
    console.error("Ошибка лайка:", err);
  }
};
</script>

<style scoped>
.post-card {
  border: 1px solid #dbdbdb;
  border-radius: 8px;
  transition: opacity 0.3s;
}
.post-card.is-deleted {
  opacity: 0.85;
  background-color: #fff3f3;
}

.short-content {
  max-height: 100px;
  overflow: hidden;
}

.expand-enter-active,
.expand-leave-active {
  transition: max-height 0.35s ease, opacity 0.3s ease;
  overflow: hidden;
}
.expand-enter-from,
.expand-leave-to {
  max-height: 0;
  opacity: 0;
}
.expand-enter-to,
.expand-leave-from {
  max-height: 800px;
  opacity: 1;
}

.card-footer {
  cursor: pointer;
}
.card-footer-item:hover {
  background: #f5f5f5;
}

.like-button .icon {
  transition: transform 0.3s ease, color 0.3s ease;
}
.like-button .icon.liked {
  color: #e74c3c;
}
.like-button .icon.animate-like {
  transform: scale(1.5);
}
</style>
