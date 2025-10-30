//*****************************************************************************
//** 1526. Minimum Number of Increments on Subarrays to Form a Target Array  **
//**                                                                leetcode **
//*****************************************************************************
//** From zeros we climb, step by step we ascend,                            **
//** Each rise where a new peak dares to bend.                               **
//** Count every change, each upward start,                                  **
//** For difference alone builds the target’s art.                           **
//*****************************************************************************

int minNumberOperations(int* target, int targetSize) {
    int f = target[0];
    for (int i = 1; i < targetSize; i++) 
    {
        if (target[i] > target[i - 1]) 
        {
            f += target[i] - target[i - 1];
        }
    }
    return f;
}