const SIZE = 9;
const BOX_SIZE = 3;

export function cloneBoard(board) {
  return board.map((row) => [...row]);
}

export function isValidMove(board, row, col, value) {
  if (value < 1 || value > 9) {
    return false;
  }

  for (let i = 0; i < SIZE; i += 1) {
    if (i !== col && board[row][i] === value) {
      return false;
    }
    if (i !== row && board[i][col] === value) {
      return false;
    }
  }

  const boxStartRow = Math.floor(row / BOX_SIZE) * BOX_SIZE;
  const boxStartCol = Math.floor(col / BOX_SIZE) * BOX_SIZE;

  for (let r = boxStartRow; r < boxStartRow + BOX_SIZE; r += 1) {
    for (let c = boxStartCol; c < boxStartCol + BOX_SIZE; c += 1) {
      if ((r !== row || c !== col) && board[r][c] === value) {
        return false;
      }
    }
  }

  return true;
}

function findEmptyCell(board) {
  for (let r = 0; r < SIZE; r += 1) {
    for (let c = 0; c < SIZE; c += 1) {
      if (board[r][c] === 0) {
        return [r, c];
      }
    }
  }
  return null;
}

function shuffle(items) {
  const array = [...items];
  for (let i = array.length - 1; i > 0; i -= 1) {
    const j = Math.floor(Math.random() * (i + 1));
    [array[i], array[j]] = [array[j], array[i]];
  }
  return array;
}

export function solveSudoku(board) {
  const empty = findEmptyCell(board);
  if (!empty) {
    return true;
  }

  const [row, col] = empty;
  for (const value of [1, 2, 3, 4, 5, 6, 7, 8, 9]) {
    board[row][col] = value;
    if (isValidMove(board, row, col, value) && solveSudoku(board)) {
      return true;
    }
  }

  board[row][col] = 0;
  return false;
}

export function generateSolvedBoard() {
  const base = [1, 2, 3, 4, 5, 6, 7, 8, 9];
  const rowGroups = shuffle([0, 1, 2]);
  const colGroups = shuffle([0, 1, 2]);
  const rows = rowGroups.flatMap((group) => shuffle([0, 1, 2]).map((offset) => group * 3 + offset));
  const cols = colGroups.flatMap((group) => shuffle([0, 1, 2]).map((offset) => group * 3 + offset));
  const nums = shuffle(base);

  return rows.map((r) =>
    cols.map((c) => {
      const pattern = (BOX_SIZE * (r % BOX_SIZE) + Math.floor(r / BOX_SIZE) + c) % SIZE;
      return nums[pattern];
    })
  );
}

export function generatePuzzle(clues = 36) {
  const safeClues = Math.max(17, Math.min(81, clues));
  const solution = generateSolvedBoard();
  const puzzle = cloneBoard(solution);

  const allCells = [];
  for (let r = 0; r < SIZE; r += 1) {
    for (let c = 0; c < SIZE; c += 1) {
      allCells.push([r, c]);
    }
  }

  const cellsToClear = 81 - safeClues;
  const clearOrder = shuffle(allCells).slice(0, cellsToClear);
  clearOrder.forEach(([r, c]) => {
    puzzle[r][c] = 0;
  });

  return { puzzle, solution };
}

export function boardHasNoZeros(board) {
  return board.every((row) => row.every((cell) => cell !== 0));
}

export function boardIsValid(board) {
  for (let r = 0; r < SIZE; r += 1) {
    for (let c = 0; c < SIZE; c += 1) {
      const value = board[r][c];
      if (value !== 0 && !isValidMove(board, r, c, value)) {
        return false;
      }
    }
  }
  return true;
}

export function boardsMatch(a, b) {
  for (let r = 0; r < SIZE; r += 1) {
    for (let c = 0; c < SIZE; c += 1) {
      if (a[r][c] !== b[r][c]) {
        return false;
      }
    }
  }
  return true;
}
