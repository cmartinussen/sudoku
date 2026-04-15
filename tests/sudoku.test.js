import { describe, expect, it } from "vitest";
import {
  boardHasNoZeros,
  boardIsValid,
  cloneBoard,
  generatePuzzle,
  generateSolvedBoard,
  isValidMove,
  solveSudoku
} from "../web/src/sudoku.js";

describe("sudoku engine", () => {
  it("creates a solved board with valid rows", () => {
    const board = generateSolvedBoard();
    board.forEach((row) => {
      const sorted = [...row].sort((a, b) => a - b);
      expect(sorted).toEqual([1, 2, 3, 4, 5, 6, 7, 8, 9]);
    });
  });

  it("creates a puzzle with requested clues", () => {
    const clues = 36;
    const { puzzle } = generatePuzzle(clues);
    const filled = puzzle.flat().filter((n) => n !== 0).length;
    expect(filled).toBe(clues);
  });

  it("solver solves generated puzzles", () => {
    const { puzzle } = generatePuzzle(36);
    const toSolve = cloneBoard(puzzle);
    const solved = solveSudoku(toSolve);
    expect(solved).toBe(true);
    expect(boardHasNoZeros(toSolve)).toBe(true);
    expect(boardIsValid(toSolve)).toBe(true);
  });

  it("validates moves correctly", () => {
    const board = [
      [5, 3, 0, 0, 7, 0, 0, 0, 0],
      [6, 0, 0, 1, 9, 5, 0, 0, 0],
      [0, 9, 8, 0, 0, 0, 0, 6, 0],
      [8, 0, 0, 0, 6, 0, 0, 0, 3],
      [4, 0, 0, 8, 0, 3, 0, 0, 1],
      [7, 0, 0, 0, 2, 0, 0, 0, 6],
      [0, 6, 0, 0, 0, 0, 2, 8, 0],
      [0, 0, 0, 4, 1, 9, 0, 0, 5],
      [0, 0, 0, 0, 8, 0, 0, 7, 9]
    ];

    board[0][2] = 4;
    expect(isValidMove(board, 0, 2, 4)).toBe(true);
    board[0][2] = 5;
    expect(isValidMove(board, 0, 2, 5)).toBe(false);
  });

  it("detects completed boards", () => {
    const solved = generateSolvedBoard();
    expect(boardHasNoZeros(solved)).toBe(true);

    const unfinished = cloneBoard(solved);
    unfinished[0][0] = 0;
    expect(boardHasNoZeros(unfinished)).toBe(false);
  });
});
