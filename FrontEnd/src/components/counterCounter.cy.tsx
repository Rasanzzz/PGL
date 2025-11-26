import { Counter } from './counter'


describe('Counter', () => {


  /// Ensure the Counter component mounts successfully
  it('component mounts', () => {
    cy.mount(<Counter />)
  })


  ///Ensure increment and decrement buttons work correctly
  // - The count starts at 0
  // - Clicking "Increment" increases the count by 1
  // - Clicking "Decrement" decreases the count by 1
  it('increments and decrements count is 0', () => {
    cy.mount(<Counter />)
    // Verify initial count is 0
    cy.get('[data-testid="count-value"]').should('have.text', 'Count: 0')
  })

  it('increments', () => {
    cy.mount(<Counter />)
    // Verify initial count is 0
    cy.get('[data-testid="count-value"]').should('have.text', 'Count: 0')
    // Click increment and verify count increases by 1
    cy.get('button').contains('Increment').click()
    cy.get('[data-testid="count-value"]').should('have.text', 'Count: 1')
  })

  it('decrements', () => {
    cy.mount(<Counter />)
    // Verify initial count is 0
    cy.get('[data-testid="count-value"]').should('have.text', 'Count: 0')
    // Click decrement and verify count Reduce by 1
    cy.get('button').contains('Decrement').click()
    cy.get('[data-testid="count-value"]').should('have.text', 'Count: -1')
  })

  it('increments from any count - verify increment adds 1 regardless of current count', () => {
    cy.mount(<Counter />)

    const testCounts = [0, 1, 2, 3, 4, 5]

    testCounts.forEach((countNumber, n) => {
      if (n > 0) {
        cy.get('[data-testid="count-value"]').should('have.text', `Count: ${countNumber}`)
      } else {
        cy.get('[data-testid="count-value"]').should('have.text', 'Count: 0')
      }
      cy.get('button').contains('Increment').click()

      cy.get('[data-testid="count-value"]').should('have.text', `Count: ${countNumber + 1}`)
    })
  })

  it('decrements from any count - verify decrement reduces 1 regardless of current count', () => {
    cy.mount(<Counter />)

    const maxCount = 5
    for (let i = 0; i < maxCount; i++) {
      cy.get('button').contains('Increment').click()
    }
    // Now decrement from maxCount down to 0 and verify each decrement reduces by 1
    const testCounts = [5, 4, 3, 2, 1, 0]

    testCounts.forEach((currentCount) => {
      // Verify current count
      cy.get('[data-testid="count-value"]').should('have.text', `Count: ${currentCount}`)

      if (currentCount > 0) {
        cy.get('button').contains('Decrement').click()
        cy.get('[data-testid="count-value"]').should('have.text', `Count: ${currentCount - 1}`)
      }
    })
  })

  // Ensure the counter does not go below 0
  it('should not go below 0', () => {
    cy.mount(<Counter />)
    
    const testCounts = [0, 1, 2, 3, 4, 5]

    testCounts.forEach((startCount) => {
      // Build up the count to startCount by incrementing
      for (let i = 0; i < startCount; i++) {
        cy.get('button').contains('Increment').click()
      }
      cy.get('[data-testid="count-value"]').should('have.text', `Count: ${startCount}`)
      cy.get('button').contains('Decrement').click()
      cy.get('[data-testid="count-value"]').invoke('text').then((text: string) => {
        const count = parseInt(text.replace('Count: ', ''), 10)
        if (count < 0) {
          throw new Error(`Count went below 0: ${count}`)
        }
      })
    })
  })
})
