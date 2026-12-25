import { createSlice, nanoid, PayloadAction } from '@reduxjs/toolkit'
import { userLoggedOut } from '@/features/auth/authSlice'
import { client } from '@/api/client'
import { createAppAsyncThunk } from '@/app/withTypes'
import type { RootState } from '@/app/store'

// --- types ---
export interface Reactions {
  thumbsUp: number
  tada: number
  heart: number
  rocket: number
  eyes: number
}
export type ReactionName = keyof Reactions

export interface Post {
  date: string
  id: string
  title: string
  content: string
  user: string
  reactions: Reactions
}

interface PostsState {
  posts: Post[]
  status: 'idle' | 'loading' | 'succeeded' | 'failed'
  error: string | null
}

const initialReactions: Reactions = {
  thumbsUp: 0, tada: 0, heart: 0, rocket: 0, eyes: 0
}

const initialState: PostsState = {
  posts: [
    {
      id:        '1',
      date:      '2025-05-01T10:00:00Z',
      title:     'Mi primer post',
      content:   'Contenido de prueba…',
      user:      '0',              
      reactions: { thumbsUp:0, tada:0, heart:0, rocket:0, eyes:0 },
    },
    {
      id:        '2',
      date:      '2025-05-02T12:00:00Z',
      title:     'Otro post',
      content:   'Más contenido…',
      user:      '2',                
      reactions: { thumbsUp:1, tada:2, heart:0, rocket:0, eyes:0 },
    },
  ],
  status: 'succeeded',
  error:  null,
}

// --- async thunk ---
export const fetchPosts = createAppAsyncThunk(
  'posts/fetchPosts',
  async () => {
    const response = await client.get<Post[]>('/fakeApi/posts')
    return response.data
  }
)

// --- slice ---
const postsSlice = createSlice({
  name: 'posts',
  initialState,
  reducers: {
    postAdded: {
      reducer(state, action: PayloadAction<Post>) {
        state.posts.push(action.payload)
      },
      prepare(title: string, content: string, userId: string) {
        return {
          payload: {
            id: nanoid(),
            date: new Date().toISOString(),
            title,
            content,
            user: userId,
            reactions: initialReactions,
          } as Post,
        }
      },
    },

    postUpdated(state, action: PayloadAction<{ id: string; title: string; content: string }>) {
      const { id, title, content } = action.payload
      const post = state.posts.find(p => p.id === id)
      if (post) {
        post.title = title
        post.content = content
      }
    },

    reactionAdded(state, action: PayloadAction<{ postId: string; reaction: ReactionName }>) {
      const { postId, reaction } = action.payload
      const post = state.posts.find(p => p.id === postId)
      if (post) {
        post.reactions[reaction]++
      }
    },
  },

  extraReducers: builder => {
    builder
      .addCase(userLoggedOut, () => initialState)
      .addCase(fetchPosts.pending, state => {
        state.status = 'loading'
      })
      .addCase(fetchPosts.fulfilled, (state, action) => {
        state.status = 'succeeded'
        state.posts = action.payload
      })
      .addCase(fetchPosts.rejected, (state, action) => {
        state.status = 'failed'
        state.error = action.error.message ?? 'Unknown error'
      })
  },
})

export const { postAdded, postUpdated, reactionAdded } = postsSlice.actions
export default postsSlice.reducer

// --- selectors ---
export const selectAllPosts = (state: RootState) => state.posts.posts
export const selectPostById = (state: RootState, id: string) =>
  state.posts.posts.find(p => p.id === id)
export const selectPostsStatus = (state: RootState) => state.posts.status
export const selectPostsError = (state: RootState) => state.posts.error