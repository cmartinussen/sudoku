import {
  boardHasNoZeros,
  boardIsValid,
  cloneBoard,
  generatePuzzle,
  isValidMove
} from "./src/sudoku.js";

const boardEl = document.getElementById("sudoku-board");
const statusEl = document.getElementById("status");
const newGameButton = document.getElementById("new-game");
const checkButton = document.getElementById("check-game");
const difficultySelect = document.getElementById("difficulty");

let puzzle = [];
let board = [];

function setStatus(text, type = "") {
  statusEl.textContent = text;
  statusEl.className = "status";
  if (type) {
    statusEl.classList.add(type);
  }
}

function createCell(row, col) {
  const input = document.createElement("input");
  input.className = "cell";
  input.inputMode = "numeric";
  input.maxLength = 1;
  input.setAttribute("aria-label", `Row ${row + 1}, Column ${col + 1}`);

  const fixedValue = puzzle[row][col];
  if (fixedValue !== 0) {
    input.value = String(fixedValue);
    input.disabled = true;
    input.dataset.fixed = "true";
    return input;
  }

  input.dataset.fixed = "false";
  input.addEventListener("input", () => {
    const normalized = input.value.replace(/[^1-9]/g, "").slice(0, 1);
    input.value = normalized;
    board[row][col] = normalized ? Number(normalized) : 0;

    if (normalized && !isValidMove(board, row, col, Number(normalized))) {
      input.classList.add("invalid");
      setStatus("That move conflicts with another number.", "error");
      return;
    }

    input.classList.remove("invalid");
    setStatus("");

    if (boardHasNoZeros(board) && boardIsValid(board)) {
      setStatus("You solved it. Nice work.", "ok");
    }
  });

  return input;
}

function renderBoard() {
  boardEl.innerHTML = "";
  for (let r = 0; r < 9; r += 1) {
    for (let c = 0; c < 9; c += 1) {
      boardEl.append(createCell(r, c));
    }
  }
}

function startGame() {
  const clues = Number(difficultySelect.value);
  const game = generatePuzzle(clues);
  puzzle = game.puzzle;
  board = cloneBoard(puzzle);
  renderBoard();
  setStatus("New game started.");
}

newGameButton.addEventListener("click", startGame);
checkButton.addEventListener("click", () => {
  if (!boardHasNoZeros(board)) {
    setStatus("Board is not complete yet.", "error");
    return;
  }

  if (boardIsValid(board)) {
    setStatus("Everything is correct. You won.", "ok");
    return;
  }

  setStatus("Some cells are incorrect. Keep going.", "error");
});

startGame();
