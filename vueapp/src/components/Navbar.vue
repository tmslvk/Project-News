<template>
  <nav class="navbar is-light">
    <div class="navbar-brand">
      <router-link
        class="navbar-item"
        to="/"
      >
        <img
          src="https://bulma.io/images/bulma-logo.png"
          alt="Logo"
          width="112"
          height="28"
        >
      </router-link>

      <a
        role="button"
        class="navbar-burger"
        :class="{ 'is-active': burgerActive }"
        @click="toggleBurger"
      >
        <span aria-hidden="true"></span>
        <span aria-hidden="true"></span>
        <span aria-hidden="true"></span>
      </a>
    </div>

    <div :class="['navbar-menu', { 'is-active': burgerActive }]">
      <div class="navbar-start is-flex is-justify-content-center is-flex-grow-1">
        <router-link
          class="navbar-item"
          to="/Feed"
        >{{ texts.feed }}</router-link>
      </div>

      <div class="navbar-end">
        <div class="navbar-item is-flex is-align-items-center">
          <div
            v-if="userLoggedIn"
            class="dropdown is-hoverable is-right"
          >
            <div class="dropdown-trigger">
              <button class="button">
                <span class="icon is-small"><i class="fa-solid fa-user"></i></span>
                <span>{{ user.username }}</span>
              </button>
            </div>
            <div class="dropdown-menu">
              <div class="dropdown-content">
                <div class="dropdown-item">
                  <p><strong>{{ user.firstname }} {{ user.lastname }}</strong></p>
                  <p>{{ user.email }}</p>
                </div>
                <hr class="dropdown-divider">
                <router-link
                  class="dropdown-item"
                  :to="{ name: 'Profile', params: { username: user.username } }"
                >
                  {{ texts.profile }}
                </router-link>
                <a
                  class="dropdown-item"
                  @click.prevent="logout"
                >{{ texts.logout }}</a>
              </div>
            </div>
          </div>

          <div
            v-else
            class="buttons ml-2"
          >
            <router-link
              class="button is-light"
              to="/LogIn"
            >{{ texts.login }}</router-link>
            <router-link
              class="button is-primary"
              to="/SignUp"
            ><strong>{{ texts.signup }}</strong></router-link>
          </div>

          <button
            class="button is-info ml-2"
            @click="toggleLanguage"
          >{{ currentLanguage }}</button>
        </div>
      </div>
    </div>
  </nav>
</template>

<script>
import { ref, computed, onMounted } from "vue";
import { useStore } from "vuex";
import { textsData } from "../resources/translations.js";

export default {
  name: "Navbar",
  setup() {
    const store = useStore();
    const burgerActive = ref(false);

    const currentLanguage = computed({
      get: () => store.state.language,
      set: (val) => store.dispatch("setLanguage", val),
    });

    const toggleBurger = () => (burgerActive.value = !burgerActive.value);
    const toggleLanguage = () =>
      (currentLanguage.value = currentLanguage.value === "EN" ? "RU" : "EN");

    const logout = () => store.dispatch("logout");

    const user = computed(() => store.state.user);
    const userLoggedIn = computed(() => !!store.state.user);

    onMounted(() => store.dispatch("setUser"));

    const texts = computed(
      () => textsData[currentLanguage.value.toLowerCase()]
    );

    return {
      burgerActive,
      toggleBurger,
      currentLanguage,
      toggleLanguage,
      user,
      userLoggedIn,
      logout,
      texts,
    };
  },
};
</script>

<style scoped>
.navbar-item.is-active {
  background-color: #00d1b2;
  color: white;
  border-radius: 4px;
}
.navbar-start {
  flex-grow: 1;
}
.button + .button {
  margin-left: 0.5rem;
}
</style>
