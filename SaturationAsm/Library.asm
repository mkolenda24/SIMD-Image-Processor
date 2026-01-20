.data
    ; Sta³e wagi (float)
    val_B REAL4 0.114
    val_G REAL4 0.587
    val_R REAL4 0.299
    
    ; Limity
    val_255 REAL4 255.0
    val_0   REAL4 0.0

.code

; void ProcessImageAsm(unsigned char* ptr, int width, int stride, int startRow, int endRow, float saturation)
; Argumenty w rejestrach (Windows x64):
; RCX = ptr
; RDX = width
; R8  = stride
; R9  = startRow
; Argumenty na stosie:
; [RSP + 40] = endRow      (przed pushami)
; [RSP + 48] = saturation  (przed pushami)

ProcessImageAsm PROC
    ; ============================================
    ; 1. PROLOG - RATOWANIE REJESTRÓW
    ; ============================================
    ; Musimy zachowaæ RBX, R12, R13, R14, bo ich u¿ywamy.
    ; Ka¿dy push to 8 bajtów. Razem 4 * 8 = 32 bajty przesuniêcia stosu.
    push rbx
    push r12
    push r13
    push r14

    ; ============================================
    ; 2. ODCZYT ARGUMENTÓW ZE STOSU
    ; ============================================
    ; Stos przesun¹³ siê o 32 bajty przez pushe.
    ; endRow (by³o +40)     -> teraz [rsp + 72]
    ; saturation (by³o +48) -> teraz [rsp + 80]

    mov eax, DWORD PTR [rsp + 72]   ; EAX = endRow
    movss xmm5, DWORD PTR [rsp + 80]; XMM5 = saturation (u¿ywamy xmm5, bo jest volatile/ulotny)

    ; R9 = startRow (licznik y)
    ; RCX = ptr (bazowy)
    ; R8 = stride

RowLoop:
    cmp r9d, eax            ; Czy y >= endRow?
    jge EndFunc             ; Koniec

    ; Oblicz adres pocz¹tku wiersza: rowPtr = ptr + (y * stride)
    mov r10, rcx            ; r10 = ptr
    mov r11, r9             ; r11 = y
    imul r11, r8            ; r11 = y * stride
    add r10, r11            ; r10 = adres wiersza

    ; Reset licznika x (R11 u¿ywamy teraz jako x)
    xor r11, r11            

ColLoop:
    cmp r11d, edx           ; Czy x >= width?
    jge NextRow

    ; --- OBLICZENIA PIKSELA ---
    ; Adres piksela = wierszPtr + (x * 3)
    mov rbx, r11
    imul rbx, 3             ; offset w bajtach (x*3)
    
    ; Wczytujemy sk³adowe B, G, R do bezpiecznych rejestrów ca³kowitych
    ; U¿ywamy movzx (rozszerzenie zerami do 32 bit), bo operujemy na bajtach
    movzx r12d, byte ptr [r10 + rbx]     ; B
    movzx r13d, byte ptr [r10 + rbx + 1] ; G
    movzx r14d, byte ptr [r10 + rbx + 2] ; R

    ; Konwersja INT -> FLOAT (do XMM0, XMM1, XMM2 - s¹ ulotne, mo¿na psuæ)
    cvtsi2ss xmm0, r12d     ; XMM0 = B_float
    cvtsi2ss xmm1, r13d     ; XMM1 = G_float
    cvtsi2ss xmm2, r14d     ; XMM2 = R_float

    ; --- Oblicz Luminancjê (Gray) w XMM3 ---
    ; Gray = B*0.114 + G*0.587 + R*0.299
    
    movss xmm3, xmm0        ; Kopia B
    mulss xmm3, val_B       ; * 0.114 (z pamiêci!)
    
    movss xmm4, xmm1        ; Kopia G (u¿ywamy XMM4 jako temp)
    mulss xmm4, val_G       ; * 0.587
    addss xmm3, xmm4        ; Suma
    
    movss xmm4, xmm2        ; Kopia R
    mulss xmm4, val_R       ; * 0.299
    addss xmm3, xmm4        ; XMM3 = GRAY

    ; --- Wzór nasycenia ---
    ; New = Gray + (Old - Gray) * Saturation

    ; 1. Oblicz NIEBIESKI (B)
    movss xmm4, xmm0        ; Kopia orygina³u B
    subss xmm4, xmm3        ; (B - Gray)
    mulss xmm4, xmm5        ; * Saturation
    addss xmm4, xmm3        ; + Gray
    cvttss2si r12d, xmm4    ; Konwersja do int (uciêcie)
    
    ; 2. Oblicz ZIELONY (G)
    movss xmm4, xmm1        ; Kopia orygina³u G
    subss xmm4, xmm3        ; (G - Gray)
    mulss xmm4, xmm5        ; * Saturation
    addss xmm4, xmm3        ; + Gray
    cvttss2si r13d, xmm4

    ; 3. Oblicz CZERWONY (R)
    movss xmm4, xmm2        ; Kopia orygina³u R
    subss xmm4, xmm3        ; (R - Gray)
    mulss xmm4, xmm5        ; * Saturation
    addss xmm4, xmm3        ; + Gray
    cvttss2si r14d, xmm4

    ; --- CLAMPING (0-255) i ZAPIS ---
    ; Musimy rêcznie pilnowaæ zakresów, bo floaty mog¹ wyjœæ ujemne lub >255

    ; -- B --
    cmp r12d, 0
    cmovl r12d, r11d        ; (Trick: jeœli <0, to co? A, zrobimy proœciej skokami)
    jge CheckBMax
    xor r12d, r12d          ; B = 0
    jmp StoreB
CheckBMax:
    cmp r12d, 255
    jle StoreB
    mov r12d, 255
StoreB:
    mov byte ptr [r10 + rbx], r12b

    ; -- G --
    cmp r13d, 0
    jge CheckGMax
    xor r13d, r13d
    jmp StoreG
CheckGMax:
    cmp r13d, 255
    jle StoreG
    mov r13d, 255
StoreG:
    mov byte ptr [r10 + rbx + 1], r13b

    ; -- R --
    cmp r14d, 0
    jge CheckRMax
    xor r14d, r14d
    jmp StoreR
CheckRMax:
    cmp r14d, 255
    jle StoreR
    mov r14d, 255
StoreR:
    mov byte ptr [r10 + rbx + 2], r14b

    ; Nastêpny piksel
    inc r11d
    jmp ColLoop

NextRow:
    inc r9d                 ; y++
    jmp RowLoop

EndFunc:
    ; ============================================
    ; 3. EPILOG - PRZYWRACANIE REJESTRÓW
    ; ============================================
    ; Musimy zdj¹æ w odwrotnej kolejnoœci!
    pop r14
    pop r13
    pop r12
    pop rbx
    
    ret
ProcessImageAsm ENDP

END